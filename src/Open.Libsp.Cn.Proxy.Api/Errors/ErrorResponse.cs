namespace Open.Libsp.Cn.Proxy.Api.Errors;

/// <summary>
/// 异常处理器生成的标准错误描述。
/// </summary>
/// <param name="StatusCode">要写入的 HTTP 状态码。</param>
/// <param name="ErrorCode">业务错误码（写入响应体的 code/errCode）。</param>
/// <param name="Message">错误说明。</param>
public sealed record ErrorResponse(int StatusCode, int ErrorCode, string Message);
