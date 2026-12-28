using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Open.Libsp.Cn.Proxy.Application.Common.Behaviors;
using Open.Libsp.Cn.Proxy.Application.Readers.Mapping;
using Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

namespace Open.Libsp.Cn.Proxy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var applicationAssembly = typeof(QueryReaderBasicInfoQuery).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));
        services.AddValidatorsFromAssembly(applicationAssembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        AddAutoMapper(services);

        return services;
    }

    private static void AddAutoMapper(IServiceCollection services)
    {
        services.AddSingleton<IMapper>(_ =>
        {
            var configuration = new MapperConfiguration(
                cfg => cfg.AddProfile<ReaderInfoMappingProfile>(),
                NullLoggerFactory.Instance);
            return configuration.CreateMapper();
        });
    }
}
