using System.Net;
using GameProtocol.Protobuf;
using GameProtocol.Serialization;
using GameServer.Game.Application;
using GameServer.Game.Application.Packets;
using Google.Protobuf;
using Microsoft.Extensions.Hosting;

namespace GameServer.Hosting;

internal sealed class GamePacketHttpHostedService : BackgroundService
{
    private readonly IGameEnvelopeDispatcher _dispatcher;
    private readonly HttpListener _listener = new();

    public GamePacketHttpHostedService(IGameEnvelopeDispatcher dispatcher)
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

            if (!LengthPrefixedProtobuf.TryDecodeEnvelope(frame, out var consumed, out var envelope) ||
                envelope is null || consumed != frame.Length)
            {
                await WriteEnvelopeAsync(resp, MakeErrorEnvelope(null, 400, "bad_frame"), cancellationToken);
                return;
            }

            var cmdContext = new CommandContext("GameHttp", Guid.Empty, false);
            Envelope result = await _dispatcher.DispatchAsync(envelope, cmdContext, cancellationToken);
            await WriteEnvelopeAsync(resp, result, cancellationToken);
        }
        catch (Exception ex)
        {
            await WriteEnvelopeAsync(resp, MakeErrorEnvelope(null, 500, $"server_error:{ex.GetType().Name}"), cancellationToken);
        }
        finally
        {
            resp.Close();
        }
    }

    private static Envelope MakeErrorEnvelope(Envelope? req, int code, string message)
    {
        var err = new ErrorResponse { Code = code, Message = message };
        return new Envelope
        {
            Id = MessageId.MsgErrorResponse,
            Seq = req?.Seq ?? 0,
            SessionToken = req?.SessionToken ?? "",
            Payload = err.ToByteString()
        };
    }

    private static async Task WriteEnvelopeAsync(HttpListenerResponse response, Envelope envelope, CancellationToken cancellationToken)
    {
        var bytes = LengthPrefixedProtobuf.EncodeEnvelope(envelope);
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
