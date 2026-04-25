namespace GameProtocol;

/// <summary>
/// 需要登录态校验的包应实现该接口，供服务端鉴权中间件读取 SessionToken。
/// </summary>
public interface IAuthTokenPacket
{
    string? SessionToken { get; }
}
