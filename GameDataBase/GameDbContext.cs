using GameDataBase.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameDataBase;

public sealed class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 约定：实体/属性名 PascalCase -> 表/列名 snake_case（避免在映射里写死列名字符串）
        modelBuilder.ApplySnakeCaseNames();
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GameDbContext).Assembly);
    }
}

