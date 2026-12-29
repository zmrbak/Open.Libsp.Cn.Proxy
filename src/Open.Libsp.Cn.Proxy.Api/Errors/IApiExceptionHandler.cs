namespace Open.Libsp.Cn.Proxy.Api.Errors;

/// <summary>
/// API 异常处理器责任链节点接口。
/// 每种异常类型实现本接口，由 <see cref="Middleware.ExceptionHandlingMiddleware"/> 选择处理。
/// </summary>
public interface IApiExceptionHandler
{
    /// <summary>判断当前处理器是否能处理指定异常。</summary>
    bool CanHandle(Exception exception);

    /// <summary>将异常转换为统一的 <see cref="ErrorResponse"/>。</summary>
    ErrorResponse CreateResponse(Exception exception);
}
