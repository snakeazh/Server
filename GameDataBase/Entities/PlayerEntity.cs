using System.ComponentModel.DataAnnotations;

namespace GameDataBase.Entities;

public sealed class PlayerEntity
{
    public Guid PlayerId { get; set; }

    public Guid AccountId { get; set; }
    public AccountEntity? Account { get; set; }

    [MaxLength(GameDbConstants.NicknameMaxLength)]
    public string Nickname { get; set; } = "";

    public int Level { get; set; } = 1;
    public long Exp { get; set; }

    public long Gold { get; set; }
    public long Gem { get; set; }

    public long Version { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public PlayerProgressEntity? Progress { get; set; }
    public List<PlayerItemEntity> Items { get; set; } = new();
}

