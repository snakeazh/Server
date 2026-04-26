using GameProtocol.Protobuf;

namespace GameServer.Game.Application.Packets;

internal interface IEnvelopeHandler
{
    MessageId Id { get; }

    Task<Envelope> HandleAsync(Envelope envelope, CommandContext context, CancellationToken cancellationToken);
}

