namespace GameServer.Infrastructure.Redis;

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public bool Enabled { get; set; }

    public string Configuration { get; set; } = "127.0.0.1:6379";

    public string KeyPrefix { get; set; } = "gameserver";

    public int SessionTtlMinutes { get; set; } = 120;

    public int AccountLockSeconds { get; set; } = 8;

    public string EnvironmentName { get; set; } = "dev";
}
