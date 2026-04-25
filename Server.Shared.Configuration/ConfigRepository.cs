using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Config;

namespace Server.Shared.Configuration;

public interface IConfigReader
{
    bool IsInitialized { get; }

    TResult Read<TResult>(Func<Tables, TResult> reader);
}

public sealed class ConfigRepository : IConfigReader
{
    private static readonly Lazy<ConfigRepository> LazyInstance = new(() => new ConfigRepository());
    private readonly object _sync = new();
    private Tables? _tables;

    private ConfigRepository()
    {
    }

    public static ConfigRepository Instance => LazyInstance.Value;

    public bool IsInitialized => _tables is not null;

    public void InitializeFromDirectory(string dataDirectory)
    {
        if (string.IsNullOrWhiteSpace(dataDirectory))
            throw new ArgumentException("配置目录不能为空。", nameof(dataDirectory));

        var fullDir = Path.GetFullPath(dataDirectory);
        if (!Directory.Exists(fullDir))
            throw new DirectoryNotFoundException($"配置目录不存在: {fullDir}");

        Initialize(fileName =>
        {
            var path = Path.Combine(fullDir, fileName + ".json");
            if (!File.Exists(path))
                throw new FileNotFoundException($"缺少配置文件: {path}", path);

            var text = File.ReadAllText(path, Encoding.UTF8);
            using var doc = JsonDocument.Parse(text);
            return doc.RootElement.Clone();
        });
    }

    public void Initialize(Func<string, JsonElement> loader)
    {
        if (loader is null)
            throw new ArgumentNullException(nameof(loader));

        lock (_sync)
        {
            if (_tables is not null)
                return;
            _tables = new Tables(loader);
        }
    }

    public TResult Read<TResult>(Func<Tables, TResult> reader)
    {
        if (reader is null)
            throw new ArgumentNullException(nameof(reader));

        var tables = _tables ?? throw new InvalidOperationException(
            "配置尚未初始化。请先调用 ConfigRepository.Instance.InitializeFromDirectory(...)。");
        return reader(tables);
    }
}
