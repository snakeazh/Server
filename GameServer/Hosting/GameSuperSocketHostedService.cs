using Server.Shared.Configuration;
using GameServer.Core.Network.SessionManager;
using GameServer.Game.Application.Packets;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace GameServer.Hosting;

internal sealed class GameSuperSocketHostedService : IHostedService, IDisposable
{
    private readonly ConnectionPool _pool;
    private readonly SessionService _sessions;
    private readonly IGameEnvelopeDispatcher _dispatcher;
    private readonly GameServerOptions _options;
    private HeartbeatService? _heartbeat;
    private IHost? _tcpHost;
    private IHost? _udpHost;

    public GameSuperSocketHostedService(
        ConnectionPool pool,
        SessionService sessions,
        IGameEnvelopeDispatcher dispatcher,
        IOptions<GameServerOptions> options)
    {
        _pool = pool;
        _sessions = sessions;
        _dispatcher = dispatcher;
        _options = options.Value;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _heartbeat = new HeartbeatService(_pool);
        var net = _options.Network;
        _tcpHost = GameHostFactory.CreateGameHost("GameTcp", net.BindIp, net.TcpPort, false, _pool, _sessions, _dispatcher);
        _udpHost = GameHostFactory.CreateGameHost("GameUdp", net.BindIp, net.UdpPort, true, _pool, _sessions, _dispatcher);

        await _tcpHost.StartAsync(cancellationToken);
        await _udpHost.StartAsync(cancellationToken);

        var id = _options.Identity;
        Console.WriteLine(
            $"[{id.ServerName}] 区服 Zone={id.ZoneId} ServerId={id.ServerId} Channel={id.Channel} | " +
            $"SuperSocket TCP {net.TcpPort}, UDP {net.UdpPort} | Tick={_options.Runtime.LogicTickMilliseconds}ms | " +
            $"MaxConn={_options.Capacity.MaxConcurrentConnections}。按 Enter 退出。");
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_tcpHost is not null)
            await _tcpHost.StopAsync(cancellationToken);
        if (_udpHost is not null)
            await _udpHost.StopAsync(cancellationToken);

        _heartbeat?.Dispose();
        _heartbeat = null;
    }

    public void Dispose()
    {
        (_tcpHost as IDisposable)?.Dispose();
        (_udpHost as IDisposable)?.Dispose();
        _tcpHost = null;
        _udpHost = null;
    }
}
