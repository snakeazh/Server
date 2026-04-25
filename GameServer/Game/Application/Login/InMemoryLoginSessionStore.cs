using System.Collections.Concurrent;

namespace GameServer.Game.Application.Login;

internal sealed class InMemoryLoginSessionStore : ILoginSessionStore
{
    private readonly ConcurrentDictionary<string, LoginSession> _byToken = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, string> _accountToToken = new(StringComparer.OrdinalIgnoreCase);

    public Task<CreateSessionResult> CreateOrReplaceSessionAsync(
        string account,
        Guid connectionId,
        string gateway,
        CancellationToken cancellationToken)
    {
        var token = $"tk_{Guid.NewGuid():N}";
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        string? replacedToken = null;
        if (_accountToToken.TryGetValue(account, out var existingToken))
        {
            replacedToken = existingToken;
            _byToken.TryRemove(existingToken, out _);
        }

        var session = new LoginSession
        {
            Account = account,
            Token = token,
            ConnectionId = connectionId,
            IssuedAtUnixSeconds = now,
            LastSeenUnixSeconds = now,
            Gateway = gateway
        };

        _accountToToken[account] = token;
        _byToken[token] = session;
        return Task.FromResult(new CreateSessionResult(session, replacedToken));
    }

    public Task<LoginSession?> GetByTokenAsync(string token, CancellationToken cancellationToken)
    {
        _byToken.TryGetValue(token, out var session);
        return Task.FromResult(session);
    }

    public Task<LoginSession?> GetByAccountAsync(string account, CancellationToken cancellationToken)
    {
        if (_accountToToken.TryGetValue(account, out var token) && _byToken.TryGetValue(token, out var session))
            return Task.FromResult<LoginSession?>(session);
        return Task.FromResult<LoginSession?>(null);
    }

    public Task<bool> RefreshSessionAsync(string token, CancellationToken cancellationToken)
    {
        if (_byToken.TryGetValue(token, out var session))
        {
            session.LastSeenUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public Task<bool> RevokeSessionAsync(string token, CancellationToken cancellationToken)
    {
        if (!_byToken.TryRemove(token, out var session))
            return Task.FromResult(false);

        _accountToToken.TryRemove(session.Account, out _);
        return Task.FromResult(true);
    }
}
