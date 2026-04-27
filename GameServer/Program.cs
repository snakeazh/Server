using System.Text;
using System.Text.Json;
using Config;
using Server.Shared.Configuration;
using GameServer.Core.Network.SessionManager;
using GameServer.Game.Application;
using GameServer.Game.Application.Handlers;
using GameServer.Game.Application.Login;
using GameServer.Game.Application.Packets;
using GameServer.Game.Application.Packets.Handlers;
using GameServer.Game.Application.Packets.Auth;
using GameServer.Hosting;
using GameServer.Infrastructure.Redis;
using GameDataBase;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Reflection;

namespace GameServer;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.Configure<GameServerOptions>(
            builder.Configuration.GetSection(GameServerOptions.SectionName));
        builder.Services.Configure<LubanDataOptions>(
            builder.Configuration.GetSection(LubanDataOptions.SectionName));
        builder.Services.Configure<RedisOptions>(
            builder.Configuration.GetSection(RedisOptions.SectionName));

        builder.Services.AddSingleton(sp =>
        {
            var opt = sp.GetRequiredService<IOptions<LubanDataOptions>>().Value;
            var env = sp.GetRequiredService<IHostEnvironment>();

            static string ResolveDir(string contentRoot, string baseDir, string configured)
            {
                if (string.IsNullOrWhiteSpace(configured))
                    return baseDir;

                if (Path.IsPathRooted(configured))
                    return configured;

                // Prefer content root so `dotnet run` works with repo-relative paths.
                return Path.Combine(contentRoot, configured);
            }

            var contentRoot = env.ContentRootPath;
            var baseDir = AppContext.BaseDirectory;
            var dir = ResolveDir(contentRoot, baseDir, opt.DataDirectory);
            if (!Directory.Exists(dir))
            {
                // Fallback to base directory for published deployments where content root may differ.
                var fallback = Path.IsPathRooted(opt.DataDirectory)
                    ? dir
                    : Path.Combine(baseDir, opt.DataDirectory);
                dir = Directory.Exists(fallback) ? fallback : dir;
            }

            if (!Directory.Exists(dir))
            {
                throw new DirectoryNotFoundException(
                    $"Luban 数据目录不存在: {dir}。请将 Luban 导出的 json 放入该目录，或修改配置 Luban:DataDirectory。");
            }

            return new Tables(name =>
            {
                var path = Path.Combine(dir, name + ".json");
                if (!File.Exists(path))
                    throw new FileNotFoundException($"缺少 Luban 表文件: {path}", path);

                var text = File.ReadAllText(path, Encoding.UTF8);
                using var doc = JsonDocument.Parse(text);
                return doc.RootElement.Clone();
            });
        });

        builder.Services.AddSingleton<ConnectionPool>();
        builder.Services.AddSingleton<SessionService>();
        builder.Services.AddSingleton<InMemoryLoginSessionStore>();
        builder.Services.AddSingleton<InMemoryLoginAccountLock>();
        builder.Services.AddSingleton<RedisKeyBuilder>();
        builder.Services.AddSingleton<ILoginApplicationService, LoginApplicationService>();
        builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var redisOptions = sp.GetRequiredService<IOptions<RedisOptions>>().Value;
            if (!redisOptions.Enabled)
                throw new InvalidOperationException("Redis is disabled.");

            var multiplexer = ConnectionMultiplexer.Connect(redisOptions.Configuration);
            sp.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping.Register(() => multiplexer.Dispose());
            return multiplexer;
        });
        builder.Services.AddSingleton<ILoginSessionStore>(sp =>
        {
            var redisOptions = sp.GetRequiredService<IOptions<RedisOptions>>().Value;
            if (!redisOptions.Enabled)
                return sp.GetRequiredService<InMemoryLoginSessionStore>();

            var options = sp.GetRequiredService<IOptions<RedisOptions>>();
            var keyBuilder = sp.GetRequiredService<RedisKeyBuilder>();
            var multiplexer = sp.GetRequiredService<IConnectionMultiplexer>();
            return new RedisLoginSessionStore(multiplexer, keyBuilder, options);
        });
        builder.Services.AddSingleton<ILoginAccountLock>(sp =>
        {
            var redisOptions = sp.GetRequiredService<IOptions<RedisOptions>>().Value;
            if (!redisOptions.Enabled)
                return sp.GetRequiredService<InMemoryLoginAccountLock>();

            var options = sp.GetRequiredService<IOptions<RedisOptions>>();
            var keyBuilder = sp.GetRequiredService<RedisKeyBuilder>();
            var multiplexer = sp.GetRequiredService<IConnectionMultiplexer>();
            return new RedisLoginAccountLock(multiplexer, keyBuilder, options);
        });
        builder.Services.AddSingleton<IHandlerAssemblyProvider>(_ =>
            new HandlerAssemblyProvider(new Assembly[]
            {
                // 外部可在这里传入需要扫描的 assembly 列表
                typeof(PingCommandHandler).Assembly,
                typeof(GameServer.Game.Application.Packets.Handlers.LoginRequestEnvelopeHandler).Assembly,
            }));
        builder.Services.AddSingleton<ICommandHandlerService, CommandHandlerService>();
        builder.Services.AddSingleton<ICommandDispatcher, CommandDispatcher>();
        builder.Services.AddSingleton<IEnvelopeHandlerService, EnvelopeHandlerService>();
        builder.Services.AddSingleton<IAuthWhitelist, DefaultAuthWhitelist>();
        builder.Services.AddSingleton<IEnvelopeAuthenticator, SessionEnvelopeAuthenticator>();
        builder.Services.AddSingleton<IGameEnvelopeDispatcher, GameEnvelopeDispatcher>();
        builder.Services.AddHostedService<GameSuperSocketHostedService>();
        builder.Services.AddHostedService<GamePacketHttpHostedService>();
        builder.Services.AddHostedService<ConsoleEnterShutdownHostedService>();

        builder.Services.AddGameDataBase(builder.Configuration);

        var host = builder.Build();
        _ = host.Services.GetRequiredService<Tables>();
        await host.RunAsync();
    }
}
