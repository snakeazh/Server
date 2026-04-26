using System.Linq;
using GameServer.Game.Application;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Game.Application.Handlers;

internal sealed class CommandHandlerService : ICommandHandlerService
{
    private readonly IReadOnlyDictionary<string, ICommandHandler> _byCommand;

    public CommandHandlerService(
        IServiceProvider serviceProvider,
        IHandlerAssemblyProvider assemblyProvider)
    {
        var dict = new Dictionary<string, ICommandHandler>(StringComparer.OrdinalIgnoreCase);

        var handlerTypes = assemblyProvider.Assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t =>
                t is { IsAbstract: false, IsInterface: false } &&
                typeof(ICommandHandler).IsAssignableFrom(t));

        foreach (var type in handlerTypes)
        {
            var handler = (ICommandHandler)ActivatorUtilities.CreateInstance(serviceProvider, type);
            dict[handler.CommandName] = handler;
        }

        _byCommand = dict;
    }

    public bool TryGetByCommand(string commandName, out ICommandHandler handler)
        => _byCommand.TryGetValue(commandName, out handler!);
}

