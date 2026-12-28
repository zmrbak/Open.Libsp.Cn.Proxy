using MediatR;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetCardInfo;

public sealed record GetCardInfoQuery(string? CardMac, bool UseCache = true) : IRequest<YunTuResponse<YunTuReaderDto>>;
