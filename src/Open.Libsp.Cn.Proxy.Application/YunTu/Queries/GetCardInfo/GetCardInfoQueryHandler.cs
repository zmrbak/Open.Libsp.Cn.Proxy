using MediatR;
using Open.Libsp.Cn.Proxy.Domain.YunTu;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetCardInfo;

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
        var cardMac = CardMac.Create(request.CardMac);
        return await _gateway.GetCardInfoAsync(cardMac, request.UseCache, cancellationToken);
    }
}
