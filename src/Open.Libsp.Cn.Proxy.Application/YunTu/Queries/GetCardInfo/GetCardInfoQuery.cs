using MediatR;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetCardInfo;

/// <summary>
/// 云图“按卡号查询读者信息”的 MediatR 查询请求。
/// <para>
/// <see cref="CardMac"/> 保持可空原始值，由 Handler 构造领域值对象时做最终校验；
/// <see cref="UseCache"/> 默认 true，false 表示强制查询后端并刷新缓存。
/// </para>
/// </summary>
public sealed record GetCardInfoQuery(string? CardMac, bool UseCache = true) : IRequest<YunTuResponse<YunTuReaderDto>>;
