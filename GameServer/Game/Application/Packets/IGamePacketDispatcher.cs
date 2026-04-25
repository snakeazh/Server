using GameProtocol;

namespace GameServer.Game.Application.Packets;

public interface IGamePacketDispatcher
{
    Task<IGamePacket> DispatchAsync(
        IGamePacket packet,
        CommandContext context,
        CancellationToken cancellationToken);
}
