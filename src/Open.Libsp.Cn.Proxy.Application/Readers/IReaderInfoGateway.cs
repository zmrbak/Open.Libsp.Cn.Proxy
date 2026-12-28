using Open.Libsp.Cn.Proxy.Domain.Readers;

namespace Open.Libsp.Cn.Proxy.Application.Readers;

public interface IReaderInfoGateway
{
    Task<ReaderInfoQueryResult> GetBasicInfoAsync(ReaderQuery query, CancellationToken cancellationToken = default);
}
