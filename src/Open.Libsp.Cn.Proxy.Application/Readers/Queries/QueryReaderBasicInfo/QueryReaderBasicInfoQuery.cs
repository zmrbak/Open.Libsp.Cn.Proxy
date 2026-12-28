using MediatR;
using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

public sealed record QueryReaderBasicInfoQuery(
    string? Type,
    string? FieldValue,
    string? LibCode,
    bool ContainAttr) : IRequest<LibspResponse<ReaderInfoDto>>;
