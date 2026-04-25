namespace GameServer.Game.Application;

public interface ICommandHandler
{
    string CommandName { get; }

    Task<CommandResult> HandleAsync(
        PacketEnvelope packet,
        CommandContext context,
        CancellationToken cancellationToken);
}
