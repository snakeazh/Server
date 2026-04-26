using GameProtocol.Protobuf;
using GameServer.Game.Application.Login;

namespace GameServer.Game.Application.Packets.Auth;

public sealed class SessionEnvelopeAuthenticator : IEnvelopeAuthenticator
{
    private readonly ILoginSessionStore _sessionStore;
    private readonly IAuthWhitelist _whitelist;

    public SessionEnvelopeAuthenticator(ILoginSessionStore sessionStore, IAuthWhitelist whitelist)
    {
        _sessionStore = sessionStore;
        _whitelist = whitelist;
    }

    public async Task<Envelope?> AuthenticateAsync(
        Envelope envelope,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        if (_whitelist.IsWhitelisted(envelope.Id))
            return null;

        if (string.IsNullOrWhiteSpace(envelope.SessionToken))
            return EnvelopeErrorFactory.MakeError(envelope, 401, "invalid_token:empty");

        var session = await _sessionStore.GetByTokenAsync(envelope.SessionToken, cancellationToken);
        if (session is null)
            return EnvelopeErrorFactory.MakeError(envelope, 401, "invalid_token:not_found");

        await _sessionStore.RefreshSessionAsync(session.Token, cancellationToken);
        context.Account = session.Account;
        context.SessionToken = session.Token;
        return null;
    }
}

