using System.Linq;
using System.Text;
using GameProtocol.Protobuf;
using GameProtocol.Serialization;
using Google.Protobuf;
using GameServer.Core.Network.SessionManager;
using GameServer.Core.Network.SuperSocket;
using GameServer.Game.Application;
using GameServer.Game.Application.Packets;
using Microsoft.Extensions.Logging;
using SuperSocket.Server;
using SuperSocket.Server.Abstractions;
using SuperSocket.Server.Abstractions.Host;
using SuperSocket.Server.Abstractions.Session;
using SuperSocket.Server.Host;

namespace GameServer.Hosting;

internal static class GameHostFactory
{
    internal static IHost CreateGameHost(
        string name,
        string bindIp,
        int port,
        bool udp,
        ConnectionPool pool,
        SessionService sessionService,
        IGameEnvelopeDispatcher dispatcher)
    {
        ISuperSocketHostBuilder<LengthPrefixedPackageInfo> builder =
            SuperSocketHostBuilder.Create<LengthPrefixedPackageInfo, LengthPrefixedProtobufPipelineFilter>();

        if (udp)
            builder = builder.UseUdp();

        return builder
            .ConfigureSuperSocket(options =>
            {
                options.Name = name;
                options.Listeners =
                [
                    new ListenOptions
                    {
                        Ip = string.IsNullOrWhiteSpace(bindIp) ? "Any" : bindIp.Trim(),
                        Port = port
                    }
                ];
            })
            .UseSessionHandler(
                async session =>
                {
                    var adapter = new SuperSocketConnectionAdapter(session);
                    session.DataContext = adapter;
                    sessionService.HandleNewConnection(adapter);
                    Console.WriteLine($"[{name}] 连接: {adapter.Id} @ {session.RemoteEndPoint}");
                    await ValueTask.CompletedTask;
                },
                async (_, _) => await ValueTask.CompletedTask)
            .UsePackageHandler(async (IAppSession session, LengthPrefixedPackageInfo package) =>
            {
                if (session.DataContext is not SuperSocketConnectionAdapter adapter)
                    return;

                if (!TryDecodeIncomingEnvelope(package.Body.Span, out var requestEnvelope))
                {
                    var errEnvelope = MakeErrorEnvelope(null, 400, "bad_frame");
                    var err = LengthPrefixedProtobuf.EncodeEnvelope(errEnvelope);
                    await session.SendAsync(err);
                    return;
                }

                var context = new CommandContext(name, adapter.Id, udp);
                var resultEnvelope = await dispatcher.DispatchAsync(requestEnvelope!, context, CancellationToken.None);
                var frame = LengthPrefixedProtobuf.EncodeEnvelope(resultEnvelope);

                adapter.NotifyData(frame);
                await session.SendAsync(frame);
            })
            .ConfigureLogging(logging => logging.ClearProviders().AddConsole())
            .Build();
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

    private static bool TryDecodeIncomingEnvelope(ReadOnlySpan<byte> data, out Envelope? envelope)
    {
        envelope = null;

        // 路径1：SuperSocket pipeline 已经帮我们切出 body，仅需反序列化 Protobuf 包体。
        try
        {
            envelope = LengthPrefixedProtobuf.DecodeEnvelopeBody(data);
            return envelope is not null;
        }
        catch
        {
            // ignored
        }

        // 路径2：兼容带长度前缀的完整 frame（某些接入方式可能直接透传整帧）。
        if (LengthPrefixedProtobuf.TryDecodeEnvelope(data, out var consumed, out var framedEnvelope) &&
            framedEnvelope is not null && consumed == data.Length)
        {
            envelope = framedEnvelope;
            return true;
        }

        return false;
    }
}
