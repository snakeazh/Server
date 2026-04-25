using GameProtocol;
using MessagePack;

namespace GameProtocol.Messages;

[MessageId(0x1FFF)]
[MessagePackObject]
public sealed class ErrorResponse : IGamePacket
{
    [Key(0)]
    public int Code { get; set; }

    [Key(1)]
    public string Message { get; set; } = "";
}
