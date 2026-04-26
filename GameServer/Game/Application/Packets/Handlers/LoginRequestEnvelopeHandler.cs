using GameProtocol.Protobuf;
using GameServer.Game.Application.Login;

namespace GameServer.Game.Application.Packets.Handlers;

internal sealed class LoginRequestEnvelopeHandler
    : EnvelopeHandlerBase<LoginRequest, LoginResponse>
{
    private readonly ILoginApplicationService _loginService;

    public LoginRequestEnvelopeHandler(ILoginApplicationService loginService)
    {
        _loginService = loginService;
    }

    protected override async Task<LoginResponse> HandleRequestAsync(
        LoginRequest request,
        Envelope envelope,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        return await _loginService.LoginAsync(request.UserName?.Trim() ?? string.Empty, context, cancellationToken);
    }

    protected override string GetResponseSessionToken(Envelope requestEnvelope, LoginResponse response, CommandContext context)
        => response.SessionToken ?? "";
}

