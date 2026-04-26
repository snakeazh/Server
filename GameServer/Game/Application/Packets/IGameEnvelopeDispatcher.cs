using GameProtocol.Protobuf;

namespace GameServer.Game.Application.Packets;

public interface IGameEnvelopeDispatcher
{
    Task<Envelope> DispatchAsync(
        Envelope envelope,
        CommandContext context,
        CancellationToken cancellationToken);
}

