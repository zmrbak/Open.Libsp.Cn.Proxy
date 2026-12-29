using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Open.Libsp.Cn.Proxy.Application.Common.Behaviors;
using Open.Libsp.Cn.Proxy.Application.Readers.Mapping;
using Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

namespace Open.Libsp.Cn.Proxy.Application;

/// <summary>
/// 应用层依赖注入入口。
/// 由 Api 层 <c>Program.cs</c> 调用，负责注册 MediatR、FluentValidation、AutoMapper。
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// 注册应用层组件。
    /// <list type="bullet">
    ///   <item><description>MediatR：扫描应用层程序集中的 Query/Handler 与管道行为；</description></item>
    ///   <item><description>FluentValidation：注册所有 <c>AbstractValidator</c> 实现；</description></item>
    ///   <item><description>ValidationBehavior：每次处理请求前自动执行校验；</description></item>
    ///   <item><description>AutoMapper：注册 <see cref="IMapper"/> 单例。</description></item>
    /// </list>
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // 以应用层某个类型所在程序集作为扫描入口，注册本层所有 MediatR Handler。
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
            // AutoMapper 17 的 MapperConfiguration 需要传入 ILoggerFactory。
            // 应用层无需输出映射日志，这里使用 NullLoggerFactory 避免引入额外日志依赖。
            var configuration = new MapperConfiguration(
                cfg => cfg.AddProfile<ReaderInfoMappingProfile>(),
                NullLoggerFactory.Instance);
            return configuration.CreateMapper();
        });
    }
}
