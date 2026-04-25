namespace Server.Shared.Configuration;

public sealed class LubanDataOptions
{
    public const string SectionName = "Luban";

    public string DataDirectory { get; set; } = "luban_json";
}
