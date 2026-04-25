using GameProtocol;
using MessagePack;

namespace GameProtocol.Messages;

[MessageId(0x1001)]
[MessagePackObject]
public sealed class LoginRequest : IGamePacket
{
    /// <summary>展示用账号；生产环境请改为票据/设备 ID 等。</summary>
    [Key(0)]
    public string UserName { get; set; } = "";

    [Key(1)]
    public string Password { get; set; } = "";
}
