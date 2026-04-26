using System.Text.Json;

namespace GameDataBase.Entities;

public sealed class PlayerProgressEntity
{
    public Guid PlayerId { get; set; }
    public PlayerEntity? Player { get; set; }

    /// <summary>
    /// Player progress stored as jsonb in PostgreSQL.
    /// </summary>
    public JsonDocument Progress { get; set; } = JsonDocument.Parse("{}");

    public DateTimeOffset UpdatedAt { get; set; }
}

