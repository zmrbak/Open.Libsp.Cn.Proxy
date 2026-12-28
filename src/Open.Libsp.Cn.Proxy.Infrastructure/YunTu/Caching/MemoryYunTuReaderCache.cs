using Microsoft.Extensions.Caching.Memory;
using Open.Libsp.Cn.Proxy.Application.YunTu;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Caching;

public sealed class MemoryYunTuReaderCache : IYunTuReaderCache
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    private readonly IMemoryCache _memoryCache;

    public MemoryYunTuReaderCache(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public YunTuResponse<YunTuReaderDto>? Get(string key)
        => _memoryCache.TryGetValue(key, out YunTuResponse<YunTuReaderDto>? cached) ? cached : null;

    public void Set(string key, YunTuResponse<YunTuReaderDto> response)
        => _memoryCache.Set(key, response, CacheDuration);
}
