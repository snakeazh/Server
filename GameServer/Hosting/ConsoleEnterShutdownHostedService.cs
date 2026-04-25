using Microsoft.Extensions.Hosting;

namespace GameServer.Hosting;

internal sealed class ConsoleEnterShutdownHostedService : BackgroundService
{
    private readonly IHostApplicationLifetime _lifetime;

    public ConsoleEnterShutdownHostedService(IHostApplicationLifetime lifetime)
    {
        _lifetime = lifetime;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // 在非交互环境（CI/后台任务/重定向输入）不启用“按 Enter 退出”。
        if (Console.IsInputRedirected)
            return;

        try
        {
            await Task.Run(() => Console.ReadLine(), stoppingToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        _lifetime.StopApplication();
    }
}
