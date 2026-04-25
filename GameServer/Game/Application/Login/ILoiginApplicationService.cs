using GameProtocol.Messages;

namespace GameServer.Game.Application.Login;

public interface ILoginApplicationService
{
    Task<LoginResponse> LoginAsync(
        string account,
        CommandContext context,
        CancellationToken cancellationToken);
}
