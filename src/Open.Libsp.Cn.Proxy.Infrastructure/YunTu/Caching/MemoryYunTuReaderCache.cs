using Microsoft.Extensions.Caching.Memory;
using Open.Libsp.Cn.Proxy.Application.YunTu;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Caching;

/// <summary>
/// 基于进程内 <see cref="IMemoryCache"/> 的云图读者响应缓存。
/// <para>
/// 使用绝对过期时间 5 分钟：写入后到期即失效，下一次请求会重新查询 LSP。
/// 缓存保存在单个进程内存中，服务重启或多实例部署时互不共享。
/// </para>
/// </summary>
public sealed class MemoryYunTuReaderCache : IYunTuReaderCache
{
    /// <summary>缓存保留时长（绝对过期，5 分钟）。</summary>
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    private readonly IMemoryCache _memoryCache;

    public MemoryYunTuReaderCache(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    /// <summary>
    /// 从内存缓存读取响应；未命中返回 null。
    /// </summary>
    public YunTuResponse<YunTuReaderDto>? Get(string key)
        => _memoryCache.TryGetValue(key, out YunTuResponse<YunTuReaderDto>? cached) ? cached : null;

    /// <summary>
    /// 写入缓存，并设置 5 分钟绝对过期。
    /// </summary>
    public void Set(string key, YunTuResponse<YunTuReaderDto> response)
        => _memoryCache.Set(key, response, CacheDuration);
}
