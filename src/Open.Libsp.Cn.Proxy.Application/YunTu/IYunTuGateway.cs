using Open.Libsp.Cn.Proxy.Domain.YunTu;

namespace Open.Libsp.Cn.Proxy.Application.YunTu;

public interface IYunTuGateway
{
    Task<YunTuResponse<YunTuReaderDto>> GetCardInfoAsync(
        CardMac cardMac,
        bool useCache = true,
        CancellationToken cancellationToken = default);

    Task<YunTuResponse<YunTuReaderDto>> GetReaderInfoAsync(
        ReaderId readerId,
        bool useCache = true,
        CancellationToken cancellationToken = default);
}
