using GameProtocol.Protobuf;

namespace GameServer.Game.Application.Packets.Auth;

public interface IAuthWhitelist
{
    bool IsWhitelisted(MessageId id);
}

