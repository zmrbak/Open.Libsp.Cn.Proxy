using MediatR;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetReaderInfo;

/// <summary>
/// 云图“按读者编号查询读者信息”的 MediatR 查询请求。
/// </summary>
/// <param name="ReaderId">调用方传入的读者编号原始值，由 Handler 做领域校验。</param>
/// <param name="UseCache">true 读取缓存；false 跳过缓存读取并强制查询后端、刷新缓存。</param>
public sealed record GetReaderInfoQuery(string? ReaderId, bool UseCache = true) : IRequest<YunTuResponse<YunTuReaderDto>>;
