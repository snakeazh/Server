using GameProtocol;
using MessagePack;

namespace GameProtocol.Messages;

[MessageId(0x1002)]
[MessagePackObject]
public sealed class LoginResponse : IGamePacket
{
    [Key(0)]
    public bool Ok { get; set; }

    [Key(1)]
    public string Message { get; set; } = "";

    /// <summary>登录成功后下发的会话令牌，可为空。</summary>
    [Key(2)]
    public string? SessionToken { get; set; }
}
