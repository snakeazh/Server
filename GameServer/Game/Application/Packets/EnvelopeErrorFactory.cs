using GameProtocol.Protobuf;
using Google.Protobuf;

namespace GameServer.Game.Application.Packets;

public static class EnvelopeErrorFactory
{
    public static Envelope MakeError(Envelope req, int code, string message)
    {
        var err = new ErrorResponse { Code = code, Message = message };
        return new Envelope
        {
            Id = MessageId.MsgErrorResponse,
            Seq = req.Seq,
            SessionToken = req.SessionToken,
            Payload = err.ToByteString()
        };
    }
}

