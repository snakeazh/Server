using System;
using System.Net;
using System.Net.Sockets;
using GameServer.Core.Network.Abstractions;

namespace GameServer.Core.Network.Implementations.Udp
{
    public class UdpConnection : IConnection
    {
        private readonly UdpClient _udpClient;
        private readonly IPEndPoint _remoteEP;

        public Guid Id { get; } = Guid.NewGuid();
        public event Action<byte[]> OnDataReceived;
        public event Action OnDisconnected;

        public UdpConnection(UdpClient udpClient, IPEndPoint remoteEP)
        {
            _udpClient = udpClient;
            _remoteEP = remoteEP;
        }

        public void HandleReceive(byte[] data) => OnDataReceived?.Invoke(data);
        public void Send(byte[] data) => _udpClient.Send(data, data.Length, _remoteEP);
        public void Disconnect() => OnDisconnected?.Invoke();
    }
}
