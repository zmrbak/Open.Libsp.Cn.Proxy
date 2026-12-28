using MediatR;
using Open.Libsp.Cn.Proxy.Application.Common;
using Open.Libsp.Cn.Proxy.Domain.Readers;

namespace Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

public sealed class QueryReaderBasicInfoQueryHandler : IRequestHandler<QueryReaderBasicInfoQuery, LibspResponse<ReaderInfoDto>>
{
    private readonly IReaderInfoGateway _gateway;

    public QueryReaderBasicInfoQueryHandler(IReaderInfoGateway gateway)
    {
        _gateway = gateway;
    }

    public async Task<LibspResponse<ReaderInfoDto>> Handle(
        QueryReaderBasicInfoQuery request,
        CancellationToken cancellationToken)
    {
        var query = ReaderQuery.Create(request.Type, request.FieldValue, request.LibCode, request.ContainAttr);
        var result = await _gateway.GetBasicInfoAsync(query, cancellationToken);

        return new LibspResponse<ReaderInfoDto>(result.Success, result.ErrorCode, result.Message, result.Data);
    }
}
