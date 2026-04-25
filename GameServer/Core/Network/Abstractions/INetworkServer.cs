using System;

namespace GameServer.Core.Network.Abstractions
{
    public interface INetworkServer
    {
        void Start(int port);
        void Stop();
        event Action<IConnection> OnConnected;
    }
}
