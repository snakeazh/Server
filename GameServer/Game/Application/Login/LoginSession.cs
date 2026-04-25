namespace GameServer.Game.Application.Login;

public sealed class LoginSession
{
    public string Account { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;

    public Guid ConnectionId { get; set; }

    public long IssuedAtUnixSeconds { get; set; }

    public long LastSeenUnixSeconds { get; set; }

    public string Gateway { get; set; } = string.Empty;
}
