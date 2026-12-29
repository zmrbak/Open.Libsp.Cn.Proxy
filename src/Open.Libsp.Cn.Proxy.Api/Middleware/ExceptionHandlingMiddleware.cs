using Open.Libsp.Cn.Proxy.Api.Errors;

namespace Open.Libsp.Cn.Proxy.Api.Middleware;

/// <summary>
/// 全局异常处理中间件。
/// <para>
/// 捕获后续管道抛出的异常，按 <see cref="IApiExceptionHandler"/> 责任链匹配处理器；
/// 没有匹配处理器时重新抛出，交由框架默认处理。
/// </para>
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IReadOnlyList<IApiExceptionHandler> _handlers;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        IEnumerable<IApiExceptionHandler> handlers,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _handlers = handlers.ToList();
        _logger = logger;
    }

    /// <summary>
    /// 执行请求并在异常时转换响应。
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            var handler = _handlers.FirstOrDefault(candidate => candidate.CanHandle(exception));
            if (handler is null)
            {
                // 未知异常不在本中间件处理范围内，继续向上抛出。
                throw;
            }

            var error = handler.CreateResponse(exception);
            if (error.StatusCode >= StatusCodes.Status500InternalServerError)
            {
                // 5xx 记录警告日志，方便排查上游/配置问题。
                _logger.LogWarning(exception, "请求处理失败：{Message}", error.Message);
            }

            await ErrorResponseWriter.WriteAsync(context, error);
        }
    }
}
