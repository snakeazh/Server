using GameProtocol.Protobuf;

namespace GameServer.Game.Application.Packets.Handlers;

internal sealed class PingRequestEnvelopeHandler
    : EnvelopeHandlerBase<PingRequest, PingResponse>
{
    protected override Task<PingResponse> HandleRequestAsync(
        PingRequest request,
        Envelope envelope,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        var resp = new PingResponse
        {
            Message = $"pong {request.Message}".Trim()
        };

        return Task.FromResult(resp);
    }
}

