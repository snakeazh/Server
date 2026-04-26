namespace GameServer.Game.Application.Packets;

internal interface IEnvelopeHandlerService
{
    bool TryGetHandler(GameProtocol.Protobuf.MessageId id, out IEnvelopeHandler handler);
}

