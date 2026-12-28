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

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(sp => new HttpClient { Timeout = TimeSpan.FromSeconds(30) });

        AddLibspProxy(services, configuration);
        AddYunTuProxy(services);

        return services;
    }

    private static void AddLibspProxy(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<LibspOptions>(configuration.GetSection(LibspOptions.SectionName));

        AddLibspAuthentication(services);
        AddLibspApiClient(services);
        AddLibspGateways(services);
    }

    private static void AddLibspAuthentication(IServiceCollection services)
    {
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
        services.AddMemoryCache();
        services.AddSingleton<IYunTuReaderCache, MemoryYunTuReaderCache>();
        services.AddSingleton<YunTuReaderInfoGateway>();
        services.AddSingleton<IYunTuGateway>(sp => new CachedYunTuReaderInfoGateway(
            sp.GetRequiredService<YunTuReaderInfoGateway>(),
            sp.GetRequiredService<IYunTuReaderCache>()));
    }
}
