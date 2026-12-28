using Open.Libsp.Cn.Proxy.Api.Errors;

namespace Open.Libsp.Cn.Proxy.Api.Middleware;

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
                throw;
            }

            var error = handler.CreateResponse(exception);
            if (error.StatusCode >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogWarning(exception, "请求处理失败：{Message}", error.Message);
            }

            await ErrorResponseWriter.WriteAsync(context, error);
        }
    }
}
