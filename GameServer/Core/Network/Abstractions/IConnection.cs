using System;

namespace GameServer.Core.Network.Abstractions
{
    public interface IConnection
    {
        Guid Id { get; }
        void Send(byte[] data);
        void Disconnect();
        event Action<byte[]> OnDataReceived;
        event Action OnDisconnected;
    }
}
