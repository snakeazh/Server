using System.Collections.Concurrent;
using GameServer.Game.Application.Handlers;

namespace GameServer.Game.Application;

internal sealed class CommandDispatcher : ICommandDispatcher
{
    private readonly ICommandHandlerService _handlerService;
    private readonly ConcurrentDictionary<string, ICommandHandler> _handlers;

    public CommandDispatcher(ICommandHandlerService handlerService)
    {
        _handlerService = handlerService;
        _handlers = new ConcurrentDictionary<string, ICommandHandler>(StringComparer.OrdinalIgnoreCase);
    }

    public async Task<CommandResult> DispatchAsync(
        PacketEnvelope packet,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        if (_handlers.TryGetValue(packet.Command, out var cached))
            return await cached.HandleAsync(packet, context, cancellationToken);

        if (!_handlerService.TryGetByCommand(packet.Command, out var handler))
            return CommandResult.Fail($"unknown_command:{packet.Command}");

        _handlers[packet.Command] = handler;
        return await handler.HandleAsync(packet, context, cancellationToken);
    }
}
