using System.Net.Http;
using System.Net.Sockets;
using GameProtocol.Protobuf;
using GameProtocol.Serialization;
using Google.Protobuf;

static class Program
{
    private static async Task<int> Main(string[] args)
    {
        if (args.Length < 2)
        {
            PrintUsage();
            return 1;
        }

        var mode = args[0].Trim().ToLowerInvariant();
        var packetType = args[1].Trim().ToLowerInvariant();

        var request = BuildRequest(packetType, args.Skip(2).ToArray());

        return mode switch
        {
            "tcp" => await SendByTcpAsync(request),
            "http" => await SendByHttpAsync(request),
            _ => FailWithUsage($"未知模式: {mode}")
        };
    }

    private static Envelope BuildRequest(string packetType, string[] payloadArgs)
    {
        return packetType switch
        {
            "login" => new Envelope
            {
                Id = MessageId.MsgLoginRequest,
                Seq = 1,
                Payload = new LoginRequest
                {
                    UserName = payloadArgs.ElementAtOrDefault(0) ?? "demo",
                    Password = payloadArgs.ElementAtOrDefault(1) ?? "123456"
                }.ToByteString()
            },
            "heartbeat" => new Envelope
            {
                Id = MessageId.MsgHeartbeatPing,
                Seq = 1,
                Payload = new HeartbeatPing
                {
                    ClientTimeUtcTicks = DateTime.UtcNow.Ticks
                }.ToByteString()
            },
            "ping" => new Envelope
            {
                Id = MessageId.MsgPingRequest,
                Seq = 1,
                SessionToken = payloadArgs.ElementAtOrDefault(1) ?? "",
                Payload = new PingRequest
                {
                    Message = payloadArgs.ElementAtOrDefault(0) ?? "ping",
                }.ToByteString()
            },
            _ => throw new ArgumentException($"未知包类型: {packetType}")
        };
    }

    private static async Task<int> SendByTcpAsync(Envelope request)
    {
        var frame = LengthPrefixedProtobuf.EncodeEnvelope(request);
        using var client = new TcpClient();
        await client.ConnectAsync("127.0.0.1", 8080);
        await using var stream = client.GetStream();
        await stream.WriteAsync(frame);

        var responseFrame = await ReadOneFrameAsync(stream);
        if (!LengthPrefixedProtobuf.TryDecodeEnvelope(responseFrame, out var consumed, out var envelope) ||
            envelope is null || consumed != responseFrame.Length)
        {
            Console.WriteLine("TCP 响应解码失败。");
            return 2;
        }

        PrintPacket("TCP", envelope);
        return 0;
    }

    private static async Task<int> SendByHttpAsync(Envelope request)
    {
        using var http = new HttpClient();
        var frame = LengthPrefixedProtobuf.EncodeEnvelope(request);
        using var content = new ByteArrayContent(frame);
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

        using var resp = await http.PostAsync("http://127.0.0.1:18080/packet", content);
        var responseFrame = await resp.Content.ReadAsByteArrayAsync();

        if (!LengthPrefixedProtobuf.TryDecodeEnvelope(responseFrame, out var consumed, out var envelope) ||
            envelope is null || consumed != responseFrame.Length)
        {
            Console.WriteLine("HTTP 响应解码失败。");
            return 2;
        }

        PrintPacket("HTTP", envelope);
        return 0;
    }

    private static async Task<byte[]> ReadOneFrameAsync(NetworkStream stream)
    {
        var header = new byte[LengthPrefixedProtobuf.LengthFieldSize];
        await ReadExactAsync(stream, header, 0, header.Length);
        var bodyLength = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(header);
        if (bodyLength < 0)
            throw new InvalidOperationException("非法帧长度。");

        var body = new byte[bodyLength];
        await ReadExactAsync(stream, body, 0, body.Length);

        var frame = new byte[header.Length + body.Length];
        Buffer.BlockCopy(header, 0, frame, 0, header.Length);
        Buffer.BlockCopy(body, 0, frame, header.Length, body.Length);
        return frame;
    }

    private static async Task ReadExactAsync(NetworkStream stream, byte[] buffer, int offset, int count)
    {
        var read = 0;
        while (read < count)
        {
            var n = await stream.ReadAsync(buffer.AsMemory(offset + read, count - read));
            if (n <= 0)
                throw new IOException("连接已关闭，读取失败。");
            read += n;
        }
    }

    private static void PrintPacket(string channel, Envelope envelope)
    {
        switch (envelope.Id)
        {
            case MessageId.MsgLoginResponse:
            {
                var login = LoginResponse.Parser.ParseFrom(envelope.Payload);
                Console.WriteLine($"[{channel}] LoginResponse ok={login.Ok} msg={login.Message} token={login.SessionToken}");
                break;
            }
            case MessageId.MsgHeartbeatPong:
            {
                var pong = HeartbeatPong.Parser.ParseFrom(envelope.Payload);
                Console.WriteLine($"[{channel}] HeartbeatPong server={pong.ServerTimeUtcTicks}");
                break;
            }
            case MessageId.MsgPingResponse:
            {
                var pong = PingResponse.Parser.ParseFrom(envelope.Payload);
                Console.WriteLine($"[{channel}] PingResponse msg={pong.Message}");
                break;
            }
            case MessageId.MsgErrorResponse:
            {
                var err = ErrorResponse.Parser.ParseFrom(envelope.Payload);
                Console.WriteLine($"[{channel}] ErrorResponse code={err.Code} msg={err.Message}");
                break;
            }
            default:
                Console.WriteLine($"[{channel}] Envelope id={envelope.Id} payload_len={envelope.Payload.Length}");
                break;
        }
    }

    private static int FailWithUsage(string message)
    {
        Console.WriteLine(message);
        PrintUsage();
        return 1;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("用法:");
        Console.WriteLine("  dotnet run --project PacketCli -- tcp login <user> <pwd>");
        Console.WriteLine("  dotnet run --project PacketCli -- tcp ping <msg> <sessionToken>");
        Console.WriteLine("  dotnet run --project PacketCli -- tcp heartbeat");
        Console.WriteLine("  dotnet run --project PacketCli -- http login <user> <pwd>");
        Console.WriteLine("  dotnet run --project PacketCli -- http ping <msg> <sessionToken>");
        Console.WriteLine("  dotnet run --project PacketCli -- http heartbeat");
    }
}
