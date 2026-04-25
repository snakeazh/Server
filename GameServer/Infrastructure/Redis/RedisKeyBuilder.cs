using Microsoft.Extensions.Options;

namespace GameServer.Infrastructure.Redis;

internal sealed class RedisKeyBuilder
{
    private readonly RedisOptions _options;

    public RedisKeyBuilder(IOptions<RedisOptions> options)
    {
        _options = options.Value;
    }

    private string Prefix => $"{_options.KeyPrefix}:{_options.EnvironmentName}:auth";

    public string TokenKey(string token) => $"{Prefix}:session:token:{token}";

    public string AccountKey(string account) => $"{Prefix}:session:account:{account}";

    public string AccountLockKey(string account) => $"{Prefix}:lock:account:{account}";
}
