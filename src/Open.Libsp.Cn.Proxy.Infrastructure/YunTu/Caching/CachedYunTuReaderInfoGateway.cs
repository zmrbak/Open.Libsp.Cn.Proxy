using System.Collections.Concurrent;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Caching;

/// <summary>
/// 云图网关的缓存装饰器。
/// <para>
/// 装饰 <see cref="IYunTuGateway"/> 内层实现，负责：
/// <list type="bullet">
///   <item><description>按缓存 key 读取/写入内存缓存（5 分钟）；</description></item>
///   <item><description>默认 useCache=true 时优先返回缓存，减少对 LSP 后端的重复查询；</description></item>
///   <item><description>useCache=false 时跳过缓存读取，直接查询后端，但成功结果仍写入缓存以便后续复用；</description></item>
///   <item><description>同 key 并发未命中时合并请求，只触发一次后端查询；</description></item>
///   <item><description>仅缓存 data != null 的成功响应，避免缓存“未查到/失败”结果。</description></item>
/// </list>
/// </para>
/// </summary>
public sealed class CachedYunTuReaderInfoGateway : IYunTuGateway
{
    private readonly IYunTuGateway _innerGateway;
    private readonly IYunTuReaderCache _cache;

    /// <summary>
    /// 正在进行中的后端查询表：key -> 共享的后端查询任务。
    /// 同一 key 的并发请求复用同一个 Lazy/Task，避免缓存击穿时重复访问 LSP。
    /// </summary>
    private readonly ConcurrentDictionary<string, Lazy<Task<YunTuResponse<YunTuReaderDto>>>> _inFlightRequests = new();

    public CachedYunTuReaderInfoGateway(IYunTuGateway innerGateway, IYunTuReaderCache cache)
    {
        _innerGateway = innerGateway;
        _cache = cache;
    }

    /// <summary>
    /// 按卡号查询：缓存 key 使用规范化后的卡号（无法规范化时使用原值）。
    /// </summary>
    public Task<YunTuResponse<YunTuReaderDto>> GetCardInfoAsync(
        CardMac cardMac,
        bool useCache = true,
        CancellationToken cancellationToken = default)
    {
        var normalizedCardMac = CardMacNormalizer.Normalize(cardMac.Value) ?? cardMac.Value;
        var cacheKey = $"YunTu:CardInfo:{normalizedCardMac}";
        return GetOrAddAsync(
            cacheKey,
            useCache,
            // 内层网关不再读缓存（传入 false），缓存策略统一由本装饰器负责。
            token => _innerGateway.GetCardInfoAsync(cardMac, false, token),
            cancellationToken);
    }

    /// <summary>
    /// 按读者编号查询：缓存 key 使用 readerID。
    /// </summary>
    public Task<YunTuResponse<YunTuReaderDto>> GetReaderInfoAsync(
        ReaderId readerId,
        bool useCache = true,
        CancellationToken cancellationToken = default)
    {
        var cacheKey = $"YunTu:ReaderInfo:{readerId.Value}";
        return GetOrAddAsync(
            cacheKey,
            useCache,
            token => _innerGateway.GetReaderInfoAsync(readerId, false, token),
            cancellationToken);
    }

    /// <summary>
    /// 统一缓存读写与并发合并逻辑。
    /// </summary>
    private async Task<YunTuResponse<YunTuReaderDto>> GetOrAddAsync(
        string cacheKey,
        bool useCache,
        Func<CancellationToken, Task<YunTuResponse<YunTuReaderDto>>> factory,
        CancellationToken cancellationToken)
    {
        if (!useCache)
        {
            // useCache=false 的语义是“跳过缓存读取，强制刷新”：
            // 直接查询后端，但依旧调用 LoadAndCacheAsync 将成功结果写入缓存。
            return await LoadAndCacheAsync(cacheKey, factory, cancellationToken);
        }

        // 读缓存命中直接返回，不访问 LSP。
        var cached = _cache.Get(cacheKey);
        if (cached is not null)
        {
            return cached;
        }

        // 同一缓存键并发未命中时只发起一次后端查询，其余请求复用该结果。
        // LazyThreadSafetyMode.ExecutionAndPublication 保证 Lazy.Value 只执行一次工厂。
        var lazyRequest = _inFlightRequests.GetOrAdd(
            cacheKey,
            _ => new Lazy<Task<YunTuResponse<YunTuReaderDto>>>(
                () => LoadAndCacheAsync(cacheKey, factory, cancellationToken),
                LazyThreadSafetyMode.ExecutionAndPublication));

        try
        {
            return await lazyRequest.Value;
        }
        finally
        {
            // 请求完成后移除进行中记录，后续请求回落为正常缓存读取。
            // 若结果失败（data == null）未写入缓存，则下一次请求会重新查后端。
            _inFlightRequests.TryRemove(new KeyValuePair<string, Lazy<Task<YunTuResponse<YunTuReaderDto>>>>(cacheKey, lazyRequest));
        }
    }

    /// <summary>
    /// 调用内层后端查询；仅在 <c>data != null</c> 时写入缓存。
    /// </summary>
    private async Task<YunTuResponse<YunTuReaderDto>> LoadAndCacheAsync(
        string cacheKey,
        Func<CancellationToken, Task<YunTuResponse<YunTuReaderDto>>> factory,
        CancellationToken cancellationToken)
    {
        var response = await factory(cancellationToken);
        if (response.Data is not null)
        {
            _cache.Set(cacheKey, response);
        }

        return response;
    }
}
