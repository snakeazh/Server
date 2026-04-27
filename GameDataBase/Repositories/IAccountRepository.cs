using GameDataBase.Entities;

namespace GameDataBase.Repositories;

public interface IAccountRepository
{
    Task<Account?> FindByPlatformUidAsync(
        string platform,
        string platformUid,
        CancellationToken cancellationToken = default);

    Task<Account> GetOrCreateAsync(
        string platform,
        string platformUid,
        CancellationToken cancellationToken = default);
}

