using Open.Libsp.Cn.Proxy.Domain.Readers;

namespace Open.Libsp.Cn.Proxy.Application.Readers;

/// <summary>
/// LSP 读者基础信息查询网关端口。
/// <para>
/// Application 层只依赖此接口，不关心 LSP 的 OAuth、HTTP 路径和 JSON 解析细节；
/// 具体实现 <c>LibspReaderInfoGateway</c> 位于 Infrastructure 层。
/// </para>
/// </summary>
public interface IReaderInfoGateway
{
    /// <summary>
    /// 调用 LSP 读者基础信息查询接口。
    /// </summary>
    /// <param name="query">已校验的读者查询条件。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    /// <returns>
    /// 业务结果包装。上游返回业务失败时通常返回 <c>Success=false</c> 的结果对象；
    /// 网络/配置/解析等基础设施异常会抛出 <c>LibspApiException</c>。
    /// </returns>
    Task<ReaderInfoQueryResult> GetBasicInfoAsync(ReaderQuery query, CancellationToken cancellationToken = default);
}
