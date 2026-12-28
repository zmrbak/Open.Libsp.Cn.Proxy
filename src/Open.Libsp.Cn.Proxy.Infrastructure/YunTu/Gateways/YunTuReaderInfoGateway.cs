using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Gateways;

public sealed class YunTuReaderInfoGateway : IYunTuGateway
{
    private readonly IReaderInfoGateway _readerInfoGateway;

    public YunTuReaderInfoGateway(IReaderInfoGateway readerInfoGateway)
    {
        _readerInfoGateway = readerInfoGateway;
    }

    public Task<YunTuResponse<YunTuReaderDto>> GetCardInfoAsync(
        CardMac cardMac,
        bool useCache = true,
        CancellationToken cancellationToken = default)
    {
        var query = YunTuReaderQueryFactory.CreateCardInfoQuery(cardMac.Value);
        return QueryAsync(query, fallbackCardMac: cardMac.Value, cancellationToken);
    }

    public Task<YunTuResponse<YunTuReaderDto>> GetReaderInfoAsync(
        ReaderId readerId,
        bool useCache = true,
        CancellationToken cancellationToken = default)
    {
        var query = YunTuReaderQueryFactory.CreateReaderInfoQuery(readerId.Value);
        return QueryAsync(query, fallbackCardMac: null, cancellationToken);
    }

    private async Task<YunTuResponse<YunTuReaderDto>> QueryAsync(
        ReaderQuery query,
        string? fallbackCardMac,
        CancellationToken cancellationToken)
    {
        var result = await _readerInfoGateway.GetBasicInfoAsync(query, cancellationToken);
        if (!result.Success)
        {
            return YunTuResponseFactory.FromFailure(result);
        }

        if (result.Data is null)
        {
            return YunTuResponseFactory.NotFound();
        }

        var dto = YunTuReaderMapper.Map(result.Data, fallbackCardMac);
        return YunTuResponseFactory.Success(dto);
    }
}
