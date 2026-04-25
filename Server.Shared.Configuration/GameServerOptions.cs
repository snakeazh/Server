namespace Server.Shared.Configuration;

public sealed class GameServerOptions
{
    public const string SectionName = "GameServer";

    public GameServerIdentityOptions Identity { get; set; } = new();
    public GameServerNetworkOptions Network { get; set; } = new();
    public GameServerCapacityOptions Capacity { get; set; } = new();
    public GameServerRuntimeOptions Runtime { get; set; } = new();
}

public sealed class GameServerIdentityOptions
{
    public int ServerId { get; set; } = 1;
    public int ZoneId { get; set; } = 1001;
    public string ServerName { get; set; } = "GameServer";
    public string Channel { get; set; } = "Intranet";
}

public sealed class GameServerNetworkOptions
{
    public string BindIp { get; set; } = "Any";
    public int TcpPort { get; set; } = 8080;
    public int UdpPort { get; set; } = 8081;
}

public sealed class GameServerCapacityOptions
{
    public int MaxConcurrentConnections { get; set; } = 5000;
}

public sealed class GameServerRuntimeOptions
{
    public int LogicTickMilliseconds { get; set; } = 33;
}
