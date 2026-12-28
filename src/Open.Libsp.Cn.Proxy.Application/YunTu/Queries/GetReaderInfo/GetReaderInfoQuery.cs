using MediatR;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetReaderInfo;

public sealed record GetReaderInfoQuery(string? ReaderID, bool UseCache = true) : IRequest<YunTuResponse<YunTuReaderDto>>;
