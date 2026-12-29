namespace Open.Libsp.Cn.Proxy.Application.Common;

/// <summary>
/// 调用 LSP 开放平台失败时抛出的异常。
/// <para>
/// 既用于基础设施层包装网络/配置/解析错误，也用于透传上游 HTTP 错误码。
/// Api 层根据 <see cref="ErrorCode"/> 决定返回 HTTP 500（配置错误）或 502（上游错误）。
/// </para>
/// </summary>
public sealed class LibspApiException : Exception
{
    /// <summary>
    /// 创建 LSP 调用异常。
    /// </summary>
    /// <param name="message">错误说明。</param>
    /// <param name="errorCode">错误码；为空时 Api 层默认按 502 处理。</param>
    /// <param name="innerException">内部异常（可选）。</param>
    public LibspApiException(string message, int? errorCode = null, Exception? innerException = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }

    /// <summary>错误码，通常为 HTTP 状态码或上游业务错误码。</summary>
    public int? ErrorCode { get; }
}
