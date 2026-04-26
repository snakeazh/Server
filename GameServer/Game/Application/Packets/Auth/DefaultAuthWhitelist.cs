using GameProtocol.Protobuf;

namespace GameServer.Game.Application.Packets.Auth;

/// <summary>
/// 默认白名单：无需 session_token 的消息。
/// 后续如需更灵活策略，可替换该实现（例如基于 Attribute/配置生成）。
/// </summary>
public sealed class DefaultAuthWhitelist : IAuthWhitelist
{
    private static readonly HashSet<MessageId> Whitelist = new()
    {
        MessageId.MsgLoginRequest,
        MessageId.MsgHeartbeatPing,
    };

    public bool IsWhitelisted(MessageId id) => Whitelist.Contains(id);
}

