using System.Buffers;
using System.Buffers.Binary;
using GameProtocol.Serialization;
using SuperSocket.ProtoBase;

namespace GameServer.Core.Network.SuperSocket;

internal sealed class LengthPrefixedProtobufPipelineFilter : FixedHeaderPipelineFilter<LengthPrefixedPackageInfo>
{
    public LengthPrefixedProtobufPipelineFilter() : base(LengthPrefixedProtobuf.LengthFieldSize)
    {
    }

    protected override int GetBodyLengthFromHeader(ref ReadOnlySequence<byte> buffer)
    {
        Span<byte> header = stackalloc byte[LengthPrefixedProtobuf.LengthFieldSize];
        buffer.Slice(0, LengthPrefixedProtobuf.LengthFieldSize).CopyTo(header);
        var bodyLength = BinaryPrimitives.ReadInt32BigEndian(header);
        return bodyLength < 0 ? 0 : bodyLength;
    }

    protected override LengthPrefixedPackageInfo DecodePackage(ref ReadOnlySequence<byte> buffer)
    {
        return new LengthPrefixedPackageInfo(buffer.ToArray());
    }
}

