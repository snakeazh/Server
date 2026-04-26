using GameProtocol.Protobuf;

namespace GameServer.Game.Application.Packets.Handlers;

internal sealed class HeartbeatPingEnvelopeHandler
    : EnvelopeHandlerBase<HeartbeatPing, HeartbeatPong>
{
    protected override Task<HeartbeatPong> HandleRequestAsync(
        HeartbeatPing request,
        Envelope envelope,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        var resp = new HeartbeatPong
        {
            ServerTimeUtcTicks = DateTime.UtcNow.Ticks
        };

        return Task.FromResult(resp);
    }
}

