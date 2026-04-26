using GameProtocol.Generated;
using GameProtocol.Protobuf;
using Google.Protobuf;

namespace GameServer.Game.Application.Packets.Handlers;

/// <summary>
/// 强类型 Envelope Handler：自动负责
/// - 解包：TRequest.Parser.ParseFrom(envelope.Payload)
/// - 调用业务：HandleRequestAsync(TRequest,...)
/// - 回包：把 TResponse.ToByteString() 封装为 Envelope
/// </summary>
internal abstract class EnvelopeHandlerBase<TRequest, TResponse> : IEnvelopeHandler
    where TRequest : class, IMessage<TRequest>
    where TResponse : class, IMessage<TResponse>
{
    public MessageId Id
    {
        get
        {
            if (!GameProtocolMessageMap.TryGetRequestId(typeof(TRequest), out var id))
                throw new InvalidOperationException("未注册的 Request 类型: " + typeof(TRequest).FullName);
            return id;
        }
    }

    protected MessageId ResponseId
    {
        get
        {
            if (!GameProtocolMessageMap.TryGetResponseId(typeof(TResponse), out var id))
                throw new InvalidOperationException("未注册的 Response 类型: " + typeof(TResponse).FullName);
            return id;
        }
    }

    public async Task<Envelope> HandleAsync(Envelope envelope, CommandContext context, CancellationToken cancellationToken)
    {
        var request = GetParser<TRequest>().ParseFrom(envelope.Payload);
        var response = await HandleRequestAsync(request, envelope, context, cancellationToken);

        var sessionToken = GetResponseSessionToken(envelope, response, context);
        return new Envelope
        {
            Id = ResponseId,
            Seq = envelope.Seq,
            SessionToken = sessionToken,
            Payload = response.ToByteString()
        };
    }

    protected abstract Task<TResponse> HandleRequestAsync(
        TRequest request,
        Envelope envelope,
        CommandContext context,
        CancellationToken cancellationToken);

    /// <summary>
    /// 默认回包 token：沿用请求 token（绝大多数接口都适用）。
    /// 登录等需要签发 token 的场景可覆盖此方法。
    /// </summary>
    protected virtual string GetResponseSessionToken(Envelope requestEnvelope, TResponse response, CommandContext context)
        => requestEnvelope.SessionToken;

    private static MessageParser<T> GetParser<T>() where T : class, IMessage<T>
        => (MessageParser<T>)typeof(T).GetProperty("Parser")!.GetValue(null)!;
}

