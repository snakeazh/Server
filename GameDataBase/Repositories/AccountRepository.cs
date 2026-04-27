using GameDataBase.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameDataBase.Repositories;

internal sealed class AccountRepository : IAccountRepository
{
    private readonly GameDbContext _db;

    public AccountRepository(GameDbContext db)
    {
        _db = db;
    }

    public Task<Account?> FindByPlatformUidAsync(
        string platform,
        string platformUid,
        CancellationToken cancellationToken = default)
    {
        return _db.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Platform == platform && x.PlatformUid == platformUid,
                cancellationToken);
    }

    public async Task<Account> GetOrCreateAsync(
        string platform,
        string platformUid,
        CancellationToken cancellationToken = default)
    {
        var existing = await _db.Accounts
            .FirstOrDefaultAsync(
                x => x.Platform == platform && x.PlatformUid == platformUid,
                cancellationToken);
        if (existing is not null)
            return existing;

        var created = new Account
        {
            AccountId = Guid.NewGuid(),
            Platform = platform,
            PlatformUid = platformUid,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        _db.Accounts.Add(created);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            return created;
        }
        catch (DbUpdateException)
        {
            // Unique constraint race: another request created it.
            var nowExisting = await _db.Accounts
                .FirstAsync(
                    x => x.Platform == platform && x.PlatformUid == platformUid,
                    cancellationToken);
            return nowExisting;
        }
    }
}

