namespace GameDataBase.Entities;

public sealed class PlayerItemEntity
{
    public Guid PlayerId { get; set; }
    public PlayerEntity? Player { get; set; }

    public int ItemId { get; set; }

    public long Quantity { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}

