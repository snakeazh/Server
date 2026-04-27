using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GameDataBase.DesignTime;

/// <summary>
/// For EF Core tools (migrations) at design-time.
/// </summary>
public sealed class GameDbContextFactory : IDesignTimeDbContextFactory<GameDbContext>
{
    public GameDbContext CreateDbContext(string[] args)
    {
        // Use an explicit connection string only for tooling.
        // Runtime should use IConfiguration + DI via AddGameDataBase().
        var connectionString =
            Environment.GetEnvironmentVariable("GAME_DB_CONNECTION") ??
            "Host=127.0.0.1;Port=5432;Database=cardwar;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<GameDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new GameDbContext(options);
    }
}

