using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Gateways;

/// <summary>
/// 云图网关核心实现：把云图查询转换成 LSP 查询，再把 LSP 数据映射为云图响应。
/// <para>
/// 本类不直接处理缓存；缓存由外层的 <c>CachedYunTuReaderInfoGateway</c> 负责。
/// </para>
/// </summary>
public sealed class YunTuReaderInfoGateway : IYunTuGateway
{
    private readonly IReaderInfoGateway _readerInfoGateway;

    public YunTuReaderInfoGateway(IReaderInfoGateway readerInfoGateway)
    {
        _readerInfoGateway = readerInfoGateway;
    }

    /// <summary>
    /// 按卡号查询：对应 LSP 查询类型 1（证号/条码号），并携带请求卡号作为映射回退值。
    /// </summary>
    public Task<YunTuResponse<YunTuReaderDto>> GetCardInfoAsync(
        CardMac cardMac,
        bool useCache = true,
        CancellationToken cancellationToken = default)
    {
        var query = YunTuReaderQueryFactory.CreateCardInfoQuery(cardMac.Value);
        return QueryAsync(query, fallbackCardMac: cardMac.Value, cancellationToken);
    }

    /// <summary>
    /// 按读者编号查询：对应 LSP 查询类型 2（账号）。
    /// </summary>
    public Task<YunTuResponse<YunTuReaderDto>> GetReaderInfoAsync(
        ReaderId readerId,
        bool useCache = true,
        CancellationToken cancellationToken = default)
    {
        var query = YunTuReaderQueryFactory.CreateReaderInfoQuery(readerId.Value);
        return QueryAsync(query, fallbackCardMac: null, cancellationToken);
    }

    /// <summary>
    /// 执行 LSP 查询，并按“上游失败 / 未查到 / 成功”三种情况生成云图响应。
    /// </summary>
    private async Task<YunTuResponse<YunTuReaderDto>> QueryAsync(
        ReaderQuery query,
        string? fallbackCardMac,
        CancellationToken cancellationToken)
    {
        var result = await _readerInfoGateway.GetBasicInfoAsync(query, cancellationToken);
        if (!result.Success)
        {
            // 上游明确返回业务失败：透传错误码与消息，data 为 null。
            return YunTuResponseFactory.FromFailure(result);
        }

        if (result.Data is null)
        {
            // 上游成功但无数据：按云图约定返回 code=1 + 未查询到读者信息。
            return YunTuResponseFactory.NotFound();
        }

        var dto = YunTuReaderMapper.Map(result.Data, fallbackCardMac);
        return YunTuResponseFactory.Success(dto);
    }
}
