using MediatR;
using Open.Libsp.Cn.Proxy.Application.Common;
using Open.Libsp.Cn.Proxy.Domain.Readers;

namespace Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

/// <summary>
/// 处理原生 LSP 读者基础信息查询请求。
/// </summary>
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
        // 由领域值对象统一校验查询类型与查询值，再调用 LSP 网关。
        var query = ReaderQuery.Create(request.Type, request.FieldValue, request.LibCode, request.ContainAttr);
        var result = await _gateway.GetBasicInfoAsync(query, cancellationToken);

        // 将网关结果映射为 LSP 风格的应用层响应。
        return new LibspResponse<ReaderInfoDto>(result.Success, result.ErrorCode, result.Message, result.Data);
    }
}
