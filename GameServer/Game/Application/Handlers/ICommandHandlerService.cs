namespace GameServer.Game.Application.Handlers;

internal interface ICommandHandlerService
{
    bool TryGetByCommand(string commandName, out ICommandHandler handler);
}

