using System.ComponentModel.DataAnnotations;

namespace GameDataBase.Entities;

public sealed class AccountEntity
{
    public Guid AccountId { get; set; }

    [MaxLength(GameDbConstants.PlatformMaxLength)]
    public string Platform { get; set; } = "";

    [MaxLength(GameDbConstants.PlatformUidMaxLength)]
    public string PlatformUid { get; set; } = "";

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? BannedUntil { get; set; }

    public PlayerEntity? Player { get; set; }
}

