using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Configuration;

namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Endpoints;

public static class LibspApiEndpoints
{
    public const string OAuthToken = "/oauth/token";

    public const string ReaderBasicInfo = "/open/fu/userinfo/basicinfo/";

    public static Uri BuildOAuthTokenUri(LibspOptions options)
    {
        var scope = string.IsNullOrWhiteSpace(options.Scope) ? "x" : options.Scope.Trim();
        var query =
            "grant_type=client_credentials" +
            $"&scope={Uri.EscapeDataString(scope)}" +
            $"&client_id={Uri.EscapeDataString(options.ClientId)}" +
            $"&client_secret={Uri.EscapeDataString(options.ClientSecret)}";

        return new Uri($"{GetBaseUrl(options)}{OAuthToken}?{query}");
    }

    public static Uri BuildUri(LibspOptions options, string relativePath)
        => new($"{GetBaseUrl(options)}{relativePath}");

    private static string GetBaseUrl(LibspOptions options)
        => string.IsNullOrWhiteSpace(options.BaseUrl) ? LibspOptions.DefaultBaseUrl : options.BaseUrl.TrimEnd('/');
}
