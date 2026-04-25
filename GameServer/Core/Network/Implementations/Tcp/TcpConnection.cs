using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using GameServer.Core.Network.Abstractions;

namespace GameServer.Core.Network.Implementations.Tcp
{
    public class TcpConnection : IConnection
    {
        private readonly TcpClient _client;
        private readonly NetworkStream _stream;

        public Guid Id { get; } = Guid.NewGuid();
        public event Action<byte[]> OnDataReceived;
        public event Action OnDisconnected;

        public TcpConnection(TcpClient client)
        {
            _client = client;
            _stream = client.GetStream();
            _ = ReceiveLoopAsync();
        }

        private async Task ReceiveLoopAsync()
        {
            var buffer = new byte[4096];
            try
            {
                while (true)
                {
                    var bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;
                    OnDataReceived?.Invoke(buffer[..bytesRead]);
                }
            }
            finally
            {
                Disconnect();
            }
        }

        public void Send(byte[] data) => _stream.Write(data, 0, data.Length);
        public void Disconnect()
        {
            _client.Close();
            OnDisconnected?.Invoke();
        }
    }
}
