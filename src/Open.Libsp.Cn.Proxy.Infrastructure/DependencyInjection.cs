using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Configuration;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Http;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Readers;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Caching;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Gateways;

namespace Open.Libsp.Cn.Proxy.Infrastructure;

/// <summary>
/// 基础设施层依赖注入入口。
/// 注册 HttpClient、LSP 配置/认证/HTTP/网关，以及云图缓存与网关装饰器。
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// 注册基础设施层组件。
    /// 由 Api 层 <c>Program.cs</c> 调用并传入配置对象。
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 全局共享一个 HttpClient，超时 30 秒；LSP OAuth 与业务 API 共用。
        services.AddSingleton(sp => new HttpClient { Timeout = TimeSpan.FromSeconds(30) });

        AddLibspProxy(services, configuration);
        AddYunTuProxy(services);

        return services;
    }

    private static void AddLibspProxy(IServiceCollection services, IConfiguration configuration)
    {
        // 将 appsettings 的 OpenLibspCn 节点绑定到 LibspOptions。
        services.Configure<LibspOptions>(configuration.GetSection(LibspOptions.SectionName));

        AddLibspAuthentication(services);
        AddLibspApiClient(services);
        AddLibspGateways(services);
    }

    private static void AddLibspAuthentication(IServiceCollection services)
    {
        // 认证相关组件均为单例，使 token 内存缓存在进程内共享。
        services.AddSingleton<LibspTokenResponseParser>();
        services.AddSingleton<LibspTokenStore>();
        services.AddSingleton(sp => new LibspOAuthClient(
            sp.GetRequiredService<HttpClient>(),
            sp.GetRequiredService<IOptions<LibspOptions>>(),
            sp.GetRequiredService<LibspTokenResponseParser>()));
        services.AddSingleton(sp => new LibspTokenProvider(
            sp.GetRequiredService<LibspOAuthClient>(),
            sp.GetRequiredService<LibspTokenStore>()));
    }

    private static void AddLibspApiClient(IServiceCollection services)
    {
        services.AddSingleton<LibspApiResponseParser>();
        services.AddSingleton(sp => new LibspApiClient(
            sp.GetRequiredService<HttpClient>(),
            sp.GetRequiredService<LibspTokenProvider>(),
            sp.GetRequiredService<IOptions<LibspOptions>>(),
            sp.GetRequiredService<LibspApiResponseParser>()));
    }

    private static void AddLibspGateways(IServiceCollection services)
    {
        services.AddSingleton<IReaderInfoGateway, LibspReaderInfoGateway>();
    }

    private static void AddYunTuProxy(IServiceCollection services)
    {
        // 注册内存缓存实现与核心云图网关。
        services.AddMemoryCache();
        services.AddSingleton<IYunTuReaderCache, MemoryYunTuReaderCache>();
        services.AddSingleton<YunTuReaderInfoGateway>();

        // 使用装饰器把缓存层包在核心网关外面：
        // 业务代码只解析 IYunTuGateway，实际得到的是 CachedYunTuReaderInfoGateway。
        services.AddSingleton<IYunTuGateway>(sp => new CachedYunTuReaderInfoGateway(
            sp.GetRequiredService<YunTuReaderInfoGateway>(),
            sp.GetRequiredService<IYunTuReaderCache>()));
    }
}
