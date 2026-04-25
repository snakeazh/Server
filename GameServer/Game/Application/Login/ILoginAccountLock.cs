namespace GameServer.Game.Application.Login;

public interface ILoginAccountLock
{
    Task<IAsyncDisposable> AcquireAsync(string account, CancellationToken cancellationToken);
}
