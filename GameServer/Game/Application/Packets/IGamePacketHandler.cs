using GameProtocol;

namespace GameServer.Game.Application.Packets;

public interface IGamePacketHandler
{
    bool CanHandle(IGamePacket packet);

    Task<IGamePacket> HandleAsync(
        IGamePacket packet,
        CommandContext context,
        CancellationToken cancellationToken);
}
