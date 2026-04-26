using GameProtocol.Protobuf;

namespace GameServer.Game.Application.Packets.Auth;

/// <summary>
/// 将鉴权/会话校验从分发器中分离出来，便于测试与替换策略。
/// 返回非空 Envelope 表示需要直接回包（通常是 ErrorResponse）。
/// </summary>
public interface IEnvelopeAuthenticator
{
    Task<Envelope?> AuthenticateAsync(
        Envelope envelope,
        CommandContext context,
        CancellationToken cancellationToken);
}

