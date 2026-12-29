namespace Open.Libsp.Cn.Proxy.Application.YunTu;

/// <summary>
/// 云图读者信息缓存抽象。
/// <para>
/// Application 层只定义读写契约，具体实现由 Infrastructure 层提供
/// （当前为 <c>MemoryYunTuReaderCache</c>，基于 <c>IMemoryCache</c>）。
/// 抽象出来便于后续替换为分布式缓存或调整过期策略。
/// </para>
/// </summary>
public interface IYunTuReaderCache
{
    /// <summary>
    /// 根据缓存 key 获取缓存的云图响应；未命中返回 <c>null</c>。
    /// </summary>
    YunTuResponse<YunTuReaderDto>? Get(string key);

    /// <summary>
    /// 将成功查询结果写入缓存（实现方决定过期时间与存储位置）。
    /// </summary>
    void Set(string key, YunTuResponse<YunTuReaderDto> response);
}
