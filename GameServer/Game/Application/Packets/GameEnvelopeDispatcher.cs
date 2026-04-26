using GameProtocol.Protobuf;
using GameServer.Game.Application.Packets.Auth;

namespace GameServer.Game.Application.Packets;

internal sealed class GameEnvelopeDispatcher : IGameEnvelopeDispatcher
{
    private readonly IEnvelopeHandlerService _handlers;
    private readonly IEnvelopeAuthenticator _authenticator;

    public GameEnvelopeDispatcher(
        IEnvelopeHandlerService handlers,
        IEnvelopeAuthenticator authenticator)
    {
        _handlers = handlers;
        _authenticator = authenticator;
    }

    public async Task<Envelope> DispatchAsync(
        Envelope envelope,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        var authError = await _authenticator.AuthenticateAsync(envelope, context, cancellationToken);
        if (authError is not null)
            return authError;

        if (!_handlers.TryGetHandler(envelope.Id, out var handler))
            return EnvelopeErrorFactory.MakeError(envelope, 404, $"unhandled_packet:{envelope.Id}");

        return await handler.HandleAsync(envelope, context, cancellationToken);
    }
}

