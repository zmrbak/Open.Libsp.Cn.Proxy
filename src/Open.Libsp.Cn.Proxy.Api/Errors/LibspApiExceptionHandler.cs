using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Api.Errors;

/// <summary>
/// LSP 调用异常处理器。
/// <para>
/// ErrorCode=500 视为本服务配置问题，返回 HTTP 500；
/// 其他错误（网络、上游 4xx/5xx、超时等）统一返回 HTTP 502 Bad Gateway。
/// 响应体中的 code 保留原始 ErrorCode，缺失时兜底 502。
/// </para>
/// </summary>
public sealed class LibspApiExceptionHandler : IApiExceptionHandler
{
    public bool CanHandle(Exception exception) => exception is LibspApiException;

    public ErrorResponse CreateResponse(Exception exception)
    {
        var apiException = (LibspApiException)exception;
        var statusCode = apiException.ErrorCode == StatusCodes.Status500InternalServerError
            ? StatusCodes.Status500InternalServerError
            : StatusCodes.Status502BadGateway;
        return new ErrorResponse(statusCode, apiException.ErrorCode ?? StatusCodes.Status502BadGateway, apiException.Message);
    }
}
