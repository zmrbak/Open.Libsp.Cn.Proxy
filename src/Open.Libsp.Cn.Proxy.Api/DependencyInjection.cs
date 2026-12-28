using Microsoft.Extensions.DependencyInjection;
using Open.Libsp.Cn.Proxy.Api.Errors;

namespace Open.Libsp.Cn.Proxy.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApiErrorHandling(this IServiceCollection services)
    {
        services.AddSingleton<IApiExceptionHandler, ValidationExceptionHandler>();
        services.AddSingleton<IApiExceptionHandler, DomainExceptionHandler>();
        services.AddSingleton<IApiExceptionHandler, LibspApiExceptionHandler>();
        return services;
    }
}
