using GameDataBase.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameDataBase.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("account");
        builder.HasKey(x => x.AccountId);

        builder.Property(x => x.Platform).IsRequired().HasMaxLength(GameDbConstants.PlatformMaxLength);
        builder.Property(x => x.PlatformUid).IsRequired().HasMaxLength(GameDbConstants.PlatformUidMaxLength);

        builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");

        builder.HasIndex(x => new { x.Platform, x.PlatformUid })
            .IsUnique()
            .HasDatabaseName("ux_account_platform_uid");
    }
}

