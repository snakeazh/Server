namespace GameServer.Game.Application.Login;

public sealed record CreateSessionResult(
    LoginSession Session,
    string? ReplacedToken);
