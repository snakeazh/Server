namespace GameServer.Core.Network.SuperSocket;

internal sealed class LengthPrefixedPackageInfo
{
    public LengthPrefixedPackageInfo(ReadOnlyMemory<byte> body)
    {
        Body = body;
    }

    public ReadOnlyMemory<byte> Body { get; }
}
