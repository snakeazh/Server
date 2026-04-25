namespace GameServer.Game.Application.Handlers;

internal sealed class PingCommandHandler : ICommandHandler
{
    public string CommandName => "ping";

    public Task<CommandResult> HandleAsync(
        PacketEnvelope packet,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        var suffix = string.IsNullOrWhiteSpace(packet.Payload) ? string.Empty : $" {packet.Payload.Trim()}";
        return Task.FromResult(CommandResult.Ok($"pong{suffix}"));
    }
}
