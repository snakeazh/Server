using GameProtocol;
using GameProtocol.Messages;

namespace GameServer.Game.Application.Packets.Handlers;

internal sealed class PingRequestPacketHandler : IGamePacketHandler
{
    public bool CanHandle(IGamePacket packet) => packet is PingRequest;

    public Task<IGamePacket> HandleAsync(
        IGamePacket packet,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        var req = (PingRequest)packet;
        IGamePacket response = new PingResponse
        {
            Message = string.IsNullOrWhiteSpace(req.Message) ? "pong" : $"pong:{req.Message.Trim()}",
            ServerTimeUtcTicks = DateTime.UtcNow.Ticks
        };
        return Task.FromResult(response);
    }
}
