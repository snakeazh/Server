using System.Reflection;

namespace GameServer.Game.Application;

internal sealed class HandlerAssemblyProvider : IHandlerAssemblyProvider
{
    public IReadOnlyList<Assembly> Assemblies { get; }

    public HandlerAssemblyProvider(IReadOnlyList<Assembly> assemblies)
    {
        Assemblies = assemblies;
    }
}

