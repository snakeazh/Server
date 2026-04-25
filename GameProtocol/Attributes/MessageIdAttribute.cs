using System;

namespace GameProtocol;

/// <summary>
/// 消息在协议中的稳定编号，会写入 MessagePack Union 判别值。
/// 数值一经发布勿改；新增消息请使用未占用编号（建议按区间划分客户端/服务端方向）。
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class MessageIdAttribute : Attribute
{
    public int Id { get; }

    public MessageIdAttribute(int id) => Id = id;
}
