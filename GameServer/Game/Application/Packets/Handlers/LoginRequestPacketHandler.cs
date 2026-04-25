using GameProtocol;
using GameProtocol.Messages;
using GameServer.Game.Application.Login;

namespace GameServer.Game.Application.Packets.Handlers;

internal sealed class LoginRequestPacketHandler : IGamePacketHandler
{
    private readonly ILoginApplicationService _loginService;

    public LoginRequestPacketHandler(ILoginApplicationService loginService)
    {
        _loginService = loginService;
    }

    public bool CanHandle(IGamePacket packet) => packet is LoginRequest;

    public async Task<IGamePacket> HandleAsync(
        IGamePacket packet,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        var req = (LoginRequest)packet;
        var userName = req.UserName?.Trim() ?? string.Empty;
        return await _loginService.LoginAsync(userName, context, cancellationToken);
    }
}
