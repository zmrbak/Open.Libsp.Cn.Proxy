using Microsoft.Extensions.DependencyInjection;
using Open.Libsp.Cn.Proxy.Api.Errors;

namespace Open.Libsp.Cn.Proxy.Api;

/// <summary>
/// Api 层自身组件的依赖注入扩展。
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// 注册异常处理器责任链。
    /// <para>
    /// 中间件会按注册顺序找到第一个 <c>CanHandle</c> 返回 true 的处理器：
    /// ValidationException -> 400，DomainException -> 400，
    /// LibspApiException -> 500/502。
    /// </para>
    /// </summary>
    public static IServiceCollection AddApiErrorHandling(this IServiceCollection services)
    {
        services.AddSingleton<IApiExceptionHandler, ValidationExceptionHandler>();
        services.AddSingleton<IApiExceptionHandler, DomainExceptionHandler>();
        services.AddSingleton<IApiExceptionHandler, LibspApiExceptionHandler>();
        return services;
    }
}
