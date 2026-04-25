using GameProtocol;
using MessagePack;

namespace GameProtocol.Messages;

[MessageId(0x1003)]
[MessagePackObject]
public sealed class HeartbeatPing : IGamePacket
{
    /// <summary>客户端单调递增或时间戳均可，用于 RTT 统计。</summary>
    [Key(0)]
    public long ClientTimeUtcTicks { get; set; }
}
