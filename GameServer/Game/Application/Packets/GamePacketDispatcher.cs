using GameProtocol;
using GameProtocol.Messages;
using GameServer.Game.Application.Login;

namespace GameServer.Game.Application.Packets;

internal sealed class GamePacketDispatcher : IGamePacketDispatcher
{
    private readonly IReadOnlyList<IGamePacketHandler> _handlers;
    private readonly ILoginSessionStore _sessionStore;
    private static readonly HashSet<Type> AuthWhitelist = new()
    {
        typeof(LoginRequest),
        typeof(HeartbeatPing),
    };

    public GamePacketDispatcher(
        IEnumerable<IGamePacketHandler> handlers,
        ILoginSessionStore sessionStore)
    {
        _handlers = handlers.ToList();
        _sessionStore = sessionStore;
    }

    public async Task<IGamePacket> DispatchAsync(
        IGamePacket packet,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        var authError = await TryAuthenticateAsync(packet, context, cancellationToken);
        if (authError is not null)
            return authError;

        foreach (var handler in _handlers)
        {
            if (handler.CanHandle(packet))
                return await handler.HandleAsync(packet, context, cancellationToken);
        }

        return new ErrorResponse
        {
            Code = 404,
            Message = $"unhandled_packet:{packet.GetType().Name}"
        };
    }

    private async Task<IGamePacket?> TryAuthenticateAsync(
        IGamePacket packet,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        if (AuthWhitelist.Contains(packet.GetType()))
            return null;

        if (packet is not IAuthTokenPacket authTokenPacket)
        {
            return new ErrorResponse
            {
                Code = 401,
                Message = $"auth_token_required:{packet.GetType().Name}"
            };
        }

        if (string.IsNullOrWhiteSpace(authTokenPacket.SessionToken))
        {
            return new ErrorResponse
            {
                Code = 401,
                Message = "invalid_token:empty"
            };
        }

        var session = await _sessionStore.GetByTokenAsync(authTokenPacket.SessionToken, cancellationToken);
        if (session is null)
        {
            return new ErrorResponse
            {
                Code = 401,
                Message = "invalid_token:not_found"
            };
        }

        await _sessionStore.RefreshSessionAsync(session.Token, cancellationToken);
        context.Account = session.Account;
        context.SessionToken = session.Token;
        return null;
    }
}
