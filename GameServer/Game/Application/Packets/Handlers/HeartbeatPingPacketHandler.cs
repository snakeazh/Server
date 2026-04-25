using GameProtocol;
using GameProtocol.Messages;

namespace GameServer.Game.Application.Packets.Handlers;

internal sealed class HeartbeatPingPacketHandler : IGamePacketHandler
{
    public bool CanHandle(IGamePacket packet) => packet is HeartbeatPing;

    public Task<IGamePacket> HandleAsync(
        IGamePacket packet,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        var ping = (HeartbeatPing)packet;
        IGamePacket response = new HeartbeatPong
        {
            ClientTimeUtcTicks = ping.ClientTimeUtcTicks,
            ServerTimeUtcTicks = DateTime.UtcNow.Ticks
        };
        return Task.FromResult(response);
    }
}
