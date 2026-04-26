namespace GameDataBase;

public sealed class DatabaseOptions
{
    public bool Enabled { get; set; } = false;

    /// <summary>
    /// Only Postgres is wired by default.
    /// Example: Host=127.0.0.1;Port=5432;Database=cardwar;Username=postgres;Password=postgres
    /// </summary>
    public string ConnectionString { get; set; } = "";

    public bool AutoMigrate { get; set; } = false;
}

