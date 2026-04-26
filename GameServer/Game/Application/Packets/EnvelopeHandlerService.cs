using GameServer.Game.Application;
using Microsoft.Extensions.DependencyInjection;

namespace GameServer.Game.Application.Packets;

internal sealed class EnvelopeHandlerService : IEnvelopeHandlerService
{
    private readonly IReadOnlyDictionary<GameProtocol.Protobuf.MessageId, IEnvelopeHandler> _handlers;

    public EnvelopeHandlerService(
        IServiceProvider serviceProvider,
        IHandlerAssemblyProvider assemblyProvider)
    {
        var dict = new Dictionary<GameProtocol.Protobuf.MessageId, IEnvelopeHandler>();

        var handlerTypes = assemblyProvider.Assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t =>
                t is { IsAbstract: false, IsInterface: false } &&
                typeof(IEnvelopeHandler).IsAssignableFrom(t));

        foreach (var type in handlerTypes)
        {
            var handler = (IEnvelopeHandler)ActivatorUtilities.CreateInstance(serviceProvider, type);
            dict[handler.Id] = handler;
        }

        _handlers = dict;
    }

    public bool TryGetHandler(GameProtocol.Protobuf.MessageId id, out IEnvelopeHandler handler)
        => _handlers.TryGetValue(id, out handler!);
}

