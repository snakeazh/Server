namespace GameServer.Game.Application;

public interface ICommandDispatcher
{
    Task<CommandResult> DispatchAsync(
        PacketEnvelope packet,
        CommandContext context,
        CancellationToken cancellationToken);
}
