using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using GameServer.Core.Network.Abstractions;

namespace GameServer.Core.Network.Implementations.Tcp
{
    public class TcpServer : INetworkServer
    {
        private TcpListener _listener;
        private readonly List<TcpConnection> _connections = new();

        public event Action<IConnection> OnConnected;

        public void Start(int port)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            _ = AcceptClientsAsync();
        }

        private async Task AcceptClientsAsync()
        {
            while (true)
            {
                var client = await _listener.AcceptTcpClientAsync();
                var connection = new TcpConnection(client);
                _connections.Add(connection);
                OnConnected?.Invoke(connection);
            }
        }

        public void Stop() => _listener?.Stop();
    }
}
