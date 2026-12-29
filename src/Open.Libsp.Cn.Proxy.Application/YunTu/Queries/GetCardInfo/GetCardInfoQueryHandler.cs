using MediatR;
using Open.Libsp.Cn.Proxy.Domain.YunTu;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetCardInfo;

/// <summary>
/// 处理按卡号查询读者信息请求。
/// <para>
/// 流程：把原始卡号转为领域值对象做最终校验 → 调用 <see cref="IYunTuGateway"/>
/// （实际注入的是带缓存装饰器的实现）→ 返回云图响应。
/// </para>
/// </summary>
public sealed class GetCardInfoQueryHandler : IRequestHandler<GetCardInfoQuery, YunTuResponse<YunTuReaderDto>>
{
    private readonly IYunTuGateway _gateway;

    public GetCardInfoQueryHandler(IYunTuGateway gateway)
    {
        _gateway = gateway;
    }

    public async Task<YunTuResponse<YunTuReaderDto>> Handle(
        GetCardInfoQuery request,
        CancellationToken cancellationToken)
    {
        // CardMac.Create 会校验非空与长度；校验失败抛 DomainException，由 Api 层转为 400。
        var cardMac = CardMac.Create(request.CardMac);
        return await _gateway.GetCardInfoAsync(cardMac, request.UseCache, cancellationToken);
    }
}
