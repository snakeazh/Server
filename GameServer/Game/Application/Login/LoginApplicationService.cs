using GameProtocol.Protobuf;

namespace GameServer.Game.Application.Login;

internal sealed class LoginApplicationService : ILoginApplicationService
{
    private readonly ILoginSessionStore _sessionStore;
    private readonly ILoginAccountLock _accountLock;

    public LoginApplicationService(
        ILoginSessionStore sessionStore,
        ILoginAccountLock accountLock)
    {
        _sessionStore = sessionStore;
        _accountLock = accountLock;
    }

    public async Task<LoginResponse> LoginAsync(
        string account,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(account))
        {
            return new LoginResponse
            {
                Ok = false,
                Message = "username_required",
                SessionToken = ""
            };
        }

        await using var _ = await _accountLock.AcquireAsync(account, cancellationToken);
        var result = await _sessionStore.CreateOrReplaceSessionAsync(
            account,
            context.ConnectionId,
            context.GatewayName,
            cancellationToken);

        return new LoginResponse
        {
            Ok = true,
            Message = string.IsNullOrEmpty(result.ReplacedToken) ? "login_ok" : "login_ok_replaced",
            SessionToken = result.Session.Token
        };
    }
}
