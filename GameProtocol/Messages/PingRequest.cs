using GameProtocol;
using MessagePack;

namespace GameProtocol.Messages;

[MessageId(0x1005)]
[MessagePackObject]
public sealed class PingRequest : IGamePacket, IAuthTokenPacket
{
    [Key(0)]
    public string Message { get; set; } = "ping";

    [Key(1)]
    public string? SessionToken { get; set; }
}
