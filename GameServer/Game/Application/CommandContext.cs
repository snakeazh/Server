namespace GameServer.Game.Application;

public sealed class CommandContext
{
    public CommandContext(string gatewayName, Guid connectionId, bool isUdp)
    {
        GatewayName = gatewayName;
        ConnectionId = connectionId;
        IsUdp = isUdp;
    }

    public string GatewayName { get; }

    public Guid ConnectionId { get; }

    public bool IsUdp { get; }

    public string? Account { get; set; }

    public string? SessionToken { get; set; }
}
