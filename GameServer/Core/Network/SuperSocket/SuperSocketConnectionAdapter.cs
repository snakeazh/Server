using System;
using System.Threading.Tasks;
using GameServer.Core.Network.Abstractions;
using SuperSocket.Connection;
using SuperSocket.Server.Abstractions.Session;
using INetworkConnection = GameServer.Core.Network.Abstractions.IConnection;

namespace GameServer.Core.Network.SuperSocket;

/// <summary>
/// 将 <see cref="IAppSession"/> 桥接到现有 <see cref="INetworkConnection"/> 抽象，便于复用 ConnectionPool / SessionService。
/// </summary>
internal sealed class SuperSocketConnectionAdapter : INetworkConnection
{
    private readonly IAppSession _session;

    public SuperSocketConnectionAdapter(IAppSession session)
    {
        _session = session;
        session.Closed += (_, _) =>
        {
            OnDisconnected?.Invoke();
            return ValueTask.CompletedTask;
        };
    }

    public Guid Id { get; } = Guid.NewGuid();

    public event Action<byte[]>? OnDataReceived;
    public event Action? OnDisconnected;

    public void NotifyData(ReadOnlySpan<byte> data)
    {
        if (data.IsEmpty)
            return;
        OnDataReceived?.Invoke(data.ToArray());
    }

    public void Send(byte[] data) => _ = _session.SendAsync(data);

    public void Disconnect() => _ = _session.CloseAsync(CloseReason.LocalClosing);
}
