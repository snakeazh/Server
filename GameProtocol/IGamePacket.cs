namespace GameProtocol;

/// <summary>
/// 所有游戏业务包的联合根类型。MessagePack 的 <c>[Union(id, typeof(...))]</c> 由源生成器根据
/// 各具体类上的 <see cref="MessageIdAttribute"/> 自动生成（见编译产物中的 IGamePacket.Union.g.cs）。
/// </summary>
public partial interface IGamePacket
{
}
