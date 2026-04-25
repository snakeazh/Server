using System.Collections.Concurrent;

namespace GameServer.Game.Application;

internal sealed class CommandDispatcher : ICommandDispatcher
{
    private readonly ConcurrentDictionary<string, ICommandHandler> _handlers;

    public CommandDispatcher(IEnumerable<ICommandHandler> handlers)
    {
        _handlers = new ConcurrentDictionary<string, ICommandHandler>(StringComparer.OrdinalIgnoreCase);
        foreach (var handler in handlers)
        {
            _handlers[handler.CommandName] = handler;
        }
    }

    public async Task<CommandResult> DispatchAsync(
        PacketEnvelope packet,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        if (!_handlers.TryGetValue(packet.Command, out var handler))
            return CommandResult.Fail($"unknown_command:{packet.Command}");

        return await handler.HandleAsync(packet, context, cancellationToken);
    }
}
