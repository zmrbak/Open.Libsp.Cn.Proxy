using MediatR;
using Open.Libsp.Cn.Proxy.Domain.YunTu;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetReaderInfo;

public sealed class GetReaderInfoQueryHandler : IRequestHandler<GetReaderInfoQuery, YunTuResponse<YunTuReaderDto>>
{
    private readonly IYunTuGateway _gateway;

    public GetReaderInfoQueryHandler(IYunTuGateway gateway)
    {
        _gateway = gateway;
    }

    public async Task<YunTuResponse<YunTuReaderDto>> Handle(
        GetReaderInfoQuery request,
        CancellationToken cancellationToken)
    {
        var readerId = ReaderId.Create(request.ReaderID);
        return await _gateway.GetReaderInfoAsync(readerId, request.UseCache, cancellationToken);
    }
}
