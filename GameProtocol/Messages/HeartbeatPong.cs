using GameProtocol;
using MessagePack;

namespace GameProtocol.Messages;

[MessageId(0x1004)]
[MessagePackObject]
public sealed class HeartbeatPong : IGamePacket
{
    [Key(0)]
    public long ClientTimeUtcTicks { get; set; }

    [Key(1)]
    public long ServerTimeUtcTicks { get; set; }
}
