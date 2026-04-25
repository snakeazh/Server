using System;
using System.Buffers.Binary;
using MessagePack;

namespace GameProtocol.Serialization;

/// <summary>
/// 4 字节大端无符号长度前缀 + MessagePack(IGamePacket) 负载。
/// 与 SuperSocket 等流式协议配合时，在管道中按长度切分后再调用 <see cref="Decode"/>。
/// </summary>
public static class LengthPrefixedMessagePack
{
    public const int LengthFieldSize = sizeof(uint);

    public static readonly MessagePackSerializerOptions SerializerOptions =
        MessagePackSerializerOptions.Standard
            .WithCompression(MessagePackCompression.Lz4Block);

    /// <summary>将包序列化为「长度前缀 + 正文」完整一帧。</summary>
    public static byte[] Encode(IGamePacket packet)
    {
        var body = MessagePackSerializer.Serialize(packet, SerializerOptions);
        var frame = new byte[LengthFieldSize + body.Length];
        BinaryPrimitives.WriteUInt32BigEndian(frame.AsSpan(0, LengthFieldSize), (uint)body.Length);
        body.AsSpan().CopyTo(frame.AsSpan(LengthFieldSize));
        return frame;
    }

    /// <summary>仅序列化包体（不含长度前缀），用于自定义组帧。</summary>
    public static byte[] EncodeBody(IGamePacket packet) =>
        MessagePackSerializer.Serialize(packet, SerializerOptions);

    /// <summary>
    /// 从缓冲区开头尝试解析一帧。若数据不足返回 false，不消耗字节。
    /// 成功时 <paramref name="consumed"/> 为整帧字节数。
    /// </summary>
    public static bool TryDecode(ReadOnlySpan<byte> buffer, out int consumed, out IGamePacket? packet)
    {
        packet = null;
        consumed = 0;

        if (buffer.Length < LengthFieldSize)
            return false;

        var payloadLength = (int)BinaryPrimitives.ReadUInt32BigEndian(buffer);
        if (payloadLength < 0)
            return false;

        var total = LengthFieldSize + payloadLength;
        if (buffer.Length < total)
            return false;

        var body = buffer.Slice(LengthFieldSize, payloadLength);
        packet = MessagePackSerializer.Deserialize<IGamePacket>(body.ToArray(), SerializerOptions);
        consumed = total;
        return true;
    }
}
