using System.Net;
using GameProtocol;
using GameProtocol.Messages;
using GameProtocol.Serialization;
using GameServer.Game.Application;
using GameServer.Game.Application.Packets;
using Microsoft.Extensions.Hosting;

namespace GameServer.Hosting;

internal sealed class GamePacketHttpHostedService : BackgroundService
{
    private readonly IGamePacketDispatcher _dispatcher;
    private readonly HttpListener _listener = new();

    public GamePacketHttpHostedService(IGamePacketDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
        _listener.Prefixes.Add("http://127.0.0.1:18080/");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _listener.Start();
        Console.WriteLine("[GameHttp] Listening on http://127.0.0.1:18080/packet");

        while (!stoppingToken.IsCancellationRequested)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (HttpListenerException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (ObjectDisposedException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            _ = ProcessRequestAsync(context, stoppingToken);
        }
    }

    private async Task ProcessRequestAsync(HttpListenerContext context, CancellationToken cancellationToken)
    {
        var req = context.Request;
        var resp = context.Response;
        resp.ContentType = "application/octet-stream";

        try
        {
            if (req.HttpMethod != "POST" || req.Url?.AbsolutePath != "/packet")
            {
                resp.StatusCode = (int)HttpStatusCode.NotFound;
                resp.Close();
                return;
            }

            using var ms = new MemoryStream();
            await req.InputStream.CopyToAsync(ms, cancellationToken);
            var frame = ms.ToArray();

            if (!LengthPrefixedMessagePack.TryDecode(frame, out var consumed, out var packet) ||
                packet is null || consumed != frame.Length)
            {
                await WritePacketAsync(resp, new ErrorResponse
                {
                    Code = 400,
                    Message = "bad_frame"
                }, cancellationToken);
                return;
            }

            var cmdContext = new CommandContext("GameHttp", Guid.Empty, false);
            IGamePacket result = await _dispatcher.DispatchAsync(packet, cmdContext, cancellationToken);
            await WritePacketAsync(resp, result, cancellationToken);
        }
        catch (Exception ex)
        {
            await WritePacketAsync(resp, new ErrorResponse
            {
                Code = 500,
                Message = $"server_error:{ex.GetType().Name}"
            }, cancellationToken);
        }
        finally
        {
            resp.Close();
        }
    }

    private static async Task WritePacketAsync(HttpListenerResponse response, IGamePacket packet, CancellationToken cancellationToken)
    {
        var bytes = LengthPrefixedMessagePack.Encode(packet);
        response.StatusCode = (int)HttpStatusCode.OK;
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes, cancellationToken);
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        if (_listener.IsListening)
            _listener.Stop();
        _listener.Close();
        return base.StopAsync(cancellationToken);
    }
}
