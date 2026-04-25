namespace GameServer.Game.Application.Login;

public interface ILoginSessionStore
{
    Task<CreateSessionResult> CreateOrReplaceSessionAsync(
        string account,
        Guid connectionId,
        string gateway,
        CancellationToken cancellationToken);

    Task<LoginSession?> GetByTokenAsync(string token, CancellationToken cancellationToken);

    Task<LoginSession?> GetByAccountAsync(string account, CancellationToken cancellationToken);

    Task<bool> RefreshSessionAsync(string token, CancellationToken cancellationToken);

    Task<bool> RevokeSessionAsync(string token, CancellationToken cancellationToken);
}
