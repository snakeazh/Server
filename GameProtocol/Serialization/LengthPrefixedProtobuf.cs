using System;
using System.Buffers.Binary;
using GameProtocol.Protobuf;
using Google.Protobuf;

namespace GameProtocol.Serialization;

/// <summary>
/// 4 字节大端无符号长度前缀 + Protobuf(Envelope) 负载。
/// 与 SuperSocket 等流式协议配合时，在管道中按长度切分后可直接对 body 调用 <see cref="DecodeEnvelopeBody"/>。
/// </summary>
public static class LengthPrefixedProtobuf
{
    public const int LengthFieldSize = sizeof(uint);

    /// <summary>将 Envelope 序列化为「长度前缀 + 正文」完整一帧。</summary>
    public static byte[] EncodeEnvelope(Envelope envelope)
    {
        var body = envelope.ToByteArray();
        var frame = new byte[LengthFieldSize + body.Length];
        BinaryPrimitives.WriteUInt32BigEndian(frame.AsSpan(0, LengthFieldSize), (uint)body.Length);
        body.AsSpan().CopyTo(frame.AsSpan(LengthFieldSize));
        return frame;
    }

    /// <summary>仅序列化 Envelope 包体（不含长度前缀），用于自定义组帧。</summary>
    public static byte[] EncodeEnvelopeBody(Envelope envelope) => envelope.ToByteArray();

    /// <summary>解析仅包含 Protobuf body 的 Envelope（不含长度前缀）。</summary>
    public static Envelope DecodeEnvelopeBody(ReadOnlySpan<byte> body) => Envelope.Parser.ParseFrom(body.ToArray());

    /// <summary>
    /// 从缓冲区开头尝试解析一帧 Envelope。若数据不足返回 false，不消耗字节。
    /// 成功时 <paramref name="consumed"/> 为整帧字节数。
    /// </summary>
    public static bool TryDecodeEnvelope(ReadOnlySpan<byte> buffer, out int consumed, out Envelope? envelope)
    {
        envelope = null;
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
        envelope = Envelope.Parser.ParseFrom(body.ToArray());
        consumed = total;
        return true;
    }
}

