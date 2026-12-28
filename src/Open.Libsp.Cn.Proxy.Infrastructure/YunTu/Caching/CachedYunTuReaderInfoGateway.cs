using System.Collections.Concurrent;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Caching;

public sealed class CachedYunTuReaderInfoGateway : IYunTuGateway
{
    private readonly IYunTuGateway _innerGateway;
    private readonly IYunTuReaderCache _cache;
    private readonly ConcurrentDictionary<string, Lazy<Task<YunTuResponse<YunTuReaderDto>>>> _inFlightRequests = new();

    public CachedYunTuReaderInfoGateway(IYunTuGateway innerGateway, IYunTuReaderCache cache)
    {
        _innerGateway = innerGateway;
        _cache = cache;
    }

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
            token => _innerGateway.GetCardInfoAsync(cardMac, false, token),
            cancellationToken);
    }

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

    private async Task<YunTuResponse<YunTuReaderDto>> GetOrAddAsync(
        string cacheKey,
        bool useCache,
        Func<CancellationToken, Task<YunTuResponse<YunTuReaderDto>>> factory,
        CancellationToken cancellationToken)
    {
        if (!useCache)
        {
            // useCache=false 跳过缓存读取，但成功结果仍写入缓存供后续请求复用。
            return await LoadAndCacheAsync(cacheKey, factory, cancellationToken);
        }

        var cached = _cache.Get(cacheKey);
        if (cached is not null)
        {
            return cached;
        }

        // 同一缓存键并发未命中时只发起一次后端查询，其余请求复用该结果。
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
            _inFlightRequests.TryRemove(new KeyValuePair<string, Lazy<Task<YunTuResponse<YunTuReaderDto>>>>(cacheKey, lazyRequest));
        }
    }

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
