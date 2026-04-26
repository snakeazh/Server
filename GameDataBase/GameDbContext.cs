using GameDataBase.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameDataBase;

public sealed class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options)
    {
    }

    public DbSet<AccountEntity> Accounts => Set<AccountEntity>();
    public DbSet<PlayerEntity> Players => Set<PlayerEntity>();
    public DbSet<PlayerItemEntity> PlayerItems => Set<PlayerItemEntity>();
    public DbSet<PlayerProgressEntity> PlayerProgresses => Set<PlayerProgressEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureAccount(modelBuilder);
        ConfigurePlayer(modelBuilder);
        ConfigurePlayerItem(modelBuilder);
        ConfigurePlayerProgress(modelBuilder);
    }

    private static void ConfigureAccount(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<AccountEntity>();

        entity.ToTable("account");
        entity.HasKey(x => x.AccountId);
        entity.Property(x => x.AccountId).HasColumnName("account_id");

        entity.Property(x => x.Platform)
            .HasColumnName("platform")
            .HasMaxLength(GameDbConstants.PlatformMaxLength)
            .IsRequired();

        entity.Property(x => x.PlatformUid)
            .HasColumnName("platform_uid")
            .HasMaxLength(GameDbConstants.PlatformUidMaxLength)
            .IsRequired();

        entity.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()")
            .IsRequired();

        entity.Property(x => x.BannedUntil)
            .HasColumnName("banned_until");

        entity.HasIndex(x => new { x.Platform, x.PlatformUid })
            .IsUnique()
            .HasDatabaseName("ux_account_platform_uid");
    }

    private static void ConfigurePlayer(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<PlayerEntity>();

        entity.ToTable("player");
        entity.HasKey(x => x.PlayerId);

        entity.Property(x => x.PlayerId).HasColumnName("player_id");

        entity.Property(x => x.AccountId).HasColumnName("account_id");
        entity.HasIndex(x => x.AccountId).HasDatabaseName("idx_player_account");

        entity.HasOne(x => x.Account)
            .WithOne(x => x.Player)
            .HasForeignKey<PlayerEntity>(x => x.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Property(x => x.Nickname)
            .HasColumnName("nickname")
            .HasMaxLength(GameDbConstants.NicknameMaxLength)
            .IsRequired();

        entity.Property(x => x.Level)
            .HasColumnName("level")
            .HasDefaultValue(1)
            .IsRequired();

        entity.Property(x => x.Exp)
            .HasColumnName("exp")
            .HasDefaultValue(0L)
            .IsRequired();

        entity.Property(x => x.Gold)
            .HasColumnName("gold")
            .HasDefaultValue(0L)
            .IsRequired();

        entity.Property(x => x.Gem)
            .HasColumnName("gem")
            .HasDefaultValue(0L)
            .IsRequired();

        entity.Property(x => x.Version)
            .HasColumnName("version")
            .HasDefaultValue(0L)
            .IsRequired();

        entity.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()")
            .IsRequired();

        entity.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()")
            .IsRequired();
    }

    private static void ConfigurePlayerItem(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<PlayerItemEntity>();

        entity.ToTable("player_item");
        entity.HasKey(x => new { x.PlayerId, x.ItemId });

        entity.Property(x => x.PlayerId).HasColumnName("player_id");
        entity.Property(x => x.ItemId).HasColumnName("item_id");

        entity.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .IsRequired();

        entity.ToTable(tb => tb.HasCheckConstraint("ck_player_item_quantity_nonnegative", "quantity >= 0"));

        entity.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()")
            .IsRequired();

        entity.HasIndex(x => x.ItemId).HasDatabaseName("idx_player_item_itemid");

        entity.HasOne(x => x.Player)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.PlayerId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigurePlayerProgress(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<PlayerProgressEntity>();

        entity.ToTable("player_progress");
        entity.HasKey(x => x.PlayerId);

        entity.Property(x => x.PlayerId).HasColumnName("player_id");

        // jsonb for PostgreSQL
        entity.Property(x => x.Progress)
            .HasColumnName("progress")
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'{}'::jsonb")
            .IsRequired();

        entity.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()")
            .IsRequired();

        entity.HasOne(x => x.Player)
            .WithOne(x => x.Progress)
            .HasForeignKey<PlayerProgressEntity>(x => x.PlayerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

