using GameProtocol.Protobuf;
using GameDataBase.Repositories;

namespace GameServer.Game.Application.Login;

internal sealed class LoginApplicationService : ILoginApplicationService
{
    private readonly ILoginSessionStore _sessionStore;
    private readonly ILoginAccountLock _accountLock;
    private readonly IAccountRepository _accountRepository;

    public LoginApplicationService(
        ILoginSessionStore sessionStore,
        ILoginAccountLock accountLock,
        IAccountRepository accountRepository)
    {
        _sessionStore = sessionStore;
        _accountLock = accountLock;
        _accountRepository = accountRepository;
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

        await using var accountLock = await _accountLock.AcquireAsync(account, cancellationToken);

        // Ensure account exists in DB (if Database:Enabled=true). This is idempotent.
        // Use a fixed platform name for now; can be replaced by real channel/platform later.
        _ = await _accountRepository.GetOrCreateAsync("default", account, cancellationToken);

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
