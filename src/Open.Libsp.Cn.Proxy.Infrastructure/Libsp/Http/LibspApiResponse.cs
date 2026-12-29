namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Http;

/// <summary>
/// LSP 接口统一响应解析结果。
/// </summary>
/// <param name="Success">上游业务是否成功。</param>
/// <param name="ErrorCode">上游错误码，成功时为 0。</param>
/// <param name="Message">上游提示信息。</param>
/// <param name="Data">业务数据。</param>
public sealed record LibspApiResponse<T>(bool Success, int ErrorCode, string? Message, T? Data);
