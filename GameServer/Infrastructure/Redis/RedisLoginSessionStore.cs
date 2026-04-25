using GameServer.Game.Application.Login;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Text.Json;

namespace GameServer.Infrastructure.Redis;

internal sealed class RedisLoginSessionStore : ILoginSessionStore
    , IDisposable
{
    private readonly IConnectionMultiplexer _redis;
    private readonly RedisKeyBuilder _keyBuilder;
    private readonly RedisOptions _options;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public RedisLoginSessionStore(
        IConnectionMultiplexer redis,
        RedisKeyBuilder keyBuilder,
        IOptions<RedisOptions> options)
    {
        _redis = redis;
        _keyBuilder = keyBuilder;
        _options = options.Value;
    }

    public async Task<CreateSessionResult> CreateOrReplaceSessionAsync(
        string account,
        Guid connectionId,
        string gateway,
        CancellationToken cancellationToken)
    {
        var db = _redis.GetDatabase();
        var expiry = TimeSpan.FromMinutes(_options.SessionTtlMinutes <= 0 ? 120 : _options.SessionTtlMinutes);
        var token = $"tk_{Guid.NewGuid():N}";
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var session = new LoginSession
        {
            Account = account,
            Token = token,
            ConnectionId = connectionId,
            IssuedAtUnixSeconds = now,
            LastSeenUnixSeconds = now,
            Gateway = gateway
        };

        var accountKey = _keyBuilder.AccountKey(account);
        var tokenKey = _keyBuilder.TokenKey(token);
        var replacedToken = await db.StringGetAsync(accountKey);
        var payload = JsonSerializer.Serialize(session, JsonOptions);

        var tran = db.CreateTransaction();
        _ = tran.StringSetAsync(accountKey, token, expiry);
        _ = tran.StringSetAsync(tokenKey, payload, expiry);
        if (replacedToken.HasValue && replacedToken.ToString() != token)
            _ = tran.KeyDeleteAsync(_keyBuilder.TokenKey(replacedToken!));

        await tran.ExecuteAsync();
        return new CreateSessionResult(session, replacedToken.HasValue ? replacedToken.ToString() : null);
    }

    public async Task<LoginSession?> GetByTokenAsync(string token, CancellationToken cancellationToken)
    {
        var db = _redis.GetDatabase();
        var raw = await db.StringGetAsync(_keyBuilder.TokenKey(token));
        if (!raw.HasValue)
            return null;
        return JsonSerializer.Deserialize<LoginSession>(raw!, JsonOptions);
    }

    public async Task<LoginSession?> GetByAccountAsync(string account, CancellationToken cancellationToken)
    {
        var db = _redis.GetDatabase();
        var token = await db.StringGetAsync(_keyBuilder.AccountKey(account));
        if (!token.HasValue)
            return null;
        return await GetByTokenAsync(token!, cancellationToken);
    }

    public async Task<bool> RefreshSessionAsync(string token, CancellationToken cancellationToken)
    {
        var db = _redis.GetDatabase();
        var key = _keyBuilder.TokenKey(token);
        var raw = await db.StringGetAsync(key);
        if (!raw.HasValue)
            return false;

        var session = JsonSerializer.Deserialize<LoginSession>(raw!, JsonOptions);
        if (session is null)
            return false;

        var expiry = TimeSpan.FromMinutes(_options.SessionTtlMinutes <= 0 ? 120 : _options.SessionTtlMinutes);
        session.LastSeenUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var payload = JsonSerializer.Serialize(session, JsonOptions);
        var tran = db.CreateTransaction();
        _ = tran.StringSetAsync(key, payload, expiry);
        _ = tran.KeyExpireAsync(_keyBuilder.AccountKey(session.Account), expiry);
        return await tran.ExecuteAsync();
    }

    public async Task<bool> RevokeSessionAsync(string token, CancellationToken cancellationToken)
    {
        var db = _redis.GetDatabase();
        var session = await GetByTokenAsync(token, cancellationToken);
        if (session is null)
            return false;

        var tran = db.CreateTransaction();
        _ = tran.KeyDeleteAsync(_keyBuilder.TokenKey(token));
        _ = tran.KeyDeleteAsync(_keyBuilder.AccountKey(session.Account));
        return await tran.ExecuteAsync();
    }

    public void Dispose()
    {
        _redis.Dispose();
    }
}
