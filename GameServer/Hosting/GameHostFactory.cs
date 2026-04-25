using System.Linq;
using System.Text;
using GameProtocol;
using GameProtocol.Messages;
using GameProtocol.Serialization;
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
        IGamePacketDispatcher dispatcher)
    {
        ISuperSocketHostBuilder<LengthPrefixedPackageInfo> builder =
            SuperSocketHostBuilder.Create<LengthPrefixedPackageInfo, LengthPrefixedMessagePackPipelineFilter>();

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

                if (!TryDecodeIncomingPacket(package.Body.Span, out var requestPacket))
                {
                    var err = LengthPrefixedMessagePack.Encode(new ErrorResponse
                    {
                        Code = 400,
                        Message = "bad_frame"
                    });
                    await session.SendAsync(err);
                    return;
                }

                var context = new CommandContext(name, adapter.Id, udp);
                var result = await dispatcher.DispatchAsync(requestPacket!, context, CancellationToken.None);
                var frame = LengthPrefixedMessagePack.Encode(result);

                adapter.NotifyData(frame);
                await session.SendAsync(frame);
            })
            .ConfigureLogging(logging => logging.ClearProviders().AddConsole())
            .Build();
    }

    private static bool TryDecodeIncomingPacket(ReadOnlySpan<byte> data, out IGamePacket? packet)
    {
        packet = null;

        // 路径1：SuperSocket pipeline 已经帮我们切出 body，仅需反序列化 MessagePack 包体。
        try
        {
            packet = MessagePack.MessagePackSerializer.Deserialize<IGamePacket>(
                data.ToArray(),
                LengthPrefixedMessagePack.SerializerOptions);
            return packet is not null;
        }
        catch
        {
            // ignored
        }

        // 路径2：兼容带长度前缀的完整 frame（某些接入方式可能直接透传整帧）。
        if (LengthPrefixedMessagePack.TryDecode(data, out var consumed, out var framedPacket) &&
            framedPacket is not null && consumed == data.Length)
        {
            packet = framedPacket;
            return true;
        }

        return false;
    }
}
