using GameServer.Game.Application.Login;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace GameServer.Infrastructure.Redis;

internal sealed class RedisLoginAccountLock : ILoginAccountLock
{
    private readonly IConnectionMultiplexer _redis;
    private readonly RedisKeyBuilder _keyBuilder;
    private readonly RedisOptions _options;

    public RedisLoginAccountLock(
        IConnectionMultiplexer redis,
        RedisKeyBuilder keyBuilder,
        IOptions<RedisOptions> options)
    {
        _redis = redis;
        _keyBuilder = keyBuilder;
        _options = options.Value;
    }

    public async Task<IAsyncDisposable> AcquireAsync(string account, CancellationToken cancellationToken)
    {
        var db = _redis.GetDatabase();
        var key = _keyBuilder.AccountLockKey(account);
        var owner = Guid.NewGuid().ToString("N");
        var expiry = TimeSpan.FromSeconds(Math.Max(1, _options.AccountLockSeconds));

        while (!cancellationToken.IsCancellationRequested)
        {
            var ok = await db.StringSetAsync(key, owner, expiry, When.NotExists);
            if (ok)
                return new Releaser(db, key, owner);

            await Task.Delay(40, cancellationToken);
        }

        throw new OperationCanceledException(cancellationToken);
    }

    private sealed class Releaser : IAsyncDisposable
    {
        private readonly IDatabase _db;
        private readonly string _key;
        private readonly string _owner;
        private bool _released;

        public Releaser(IDatabase db, string key, string owner)
        {
            _db = db;
            _key = key;
            _owner = owner;
        }

        public async ValueTask DisposeAsync()
        {
            if (_released)
                return;

            _released = true;
            var script = LuaScript.Prepare(@"
if redis.call('GET', @key) == @owner then
  return redis.call('DEL', @key)
else
  return 0
end");
            await _db.ScriptEvaluateAsync(script, new { key = (RedisKey)_key, owner = (RedisValue)_owner });
        }
    }
}
