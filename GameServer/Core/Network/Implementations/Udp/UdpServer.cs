using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using GameServer.Core.Network.Abstractions;

namespace GameServer.Core.Network.Implementations.Udp
{
    public class UdpServer : INetworkServer
    {
        private UdpClient _udpClient;
        private readonly ConcurrentDictionary<IPEndPoint, UdpConnection> _connections = new();

        public event Action<IConnection> OnConnected;

        public void Start(int port)
        {
            _udpClient = new UdpClient(port);
            _ = ReceiveLoopAsync();
        }

        private async Task ReceiveLoopAsync()
        {
            while (true)
            {
                var result = await _udpClient.ReceiveAsync();
                if (!_connections.TryGetValue(result.RemoteEndPoint, out var connection))
                {
                    connection = new UdpConnection(_udpClient, result.RemoteEndPoint);
                    _connections[result.RemoteEndPoint] = connection;
                    OnConnected?.Invoke(connection);
                }
                connection.HandleReceive(result.Buffer);
            }
        }

        public void Stop() => _udpClient.Close();
    }
}
