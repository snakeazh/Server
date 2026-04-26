using System.Reflection;

namespace GameServer.Game.Application;

internal interface IHandlerAssemblyProvider
{
    IReadOnlyList<Assembly> Assemblies { get; }
}

