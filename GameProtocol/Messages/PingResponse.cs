using GameProtocol;
using MessagePack;

namespace GameProtocol.Messages;

[MessageId(0x1006)]
[MessagePackObject]
public sealed class PingResponse : IGamePacket
{
    [Key(0)]
    public string Message { get; set; } = "pong";

    [Key(1)]
    public long ServerTimeUtcTicks { get; set; }
}
