using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Configuration;

namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Endpoints;

/// <summary>
/// LSP 开放平台接口路径与 URL 构造工具。
/// 集中维护路径常量，避免在多个客户端中硬编码。
/// </summary>
public static class LibspApiEndpoints
{
    /// <summary>OAuth 获取 access_token 的路径。</summary>
    public const string OAuthToken = "/oauth/token";

    /// <summary>
    /// 读者基础信息查询路径。
    /// 注意：LSP 要求末尾带斜杠，缺少斜杠可能返回 405。
    /// </summary>
    public const string ReaderBasicInfo = "/open/fu/userinfo/basicinfo/";

    /// <summary>
    /// 构造客户端凭据模式获取 token 的完整 GET 地址。
    /// 所有查询参数均做 URL 编码，Scope 为空时回退为 <c>x</c>。
    /// </summary>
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

    /// <summary>
    /// 根据配置的基础地址与相对路径拼接完整接口地址。
    /// </summary>
    public static Uri BuildUri(LibspOptions options, string relativePath)
        => new($"{GetBaseUrl(options)}{relativePath}");

    private static string GetBaseUrl(LibspOptions options)
        => string.IsNullOrWhiteSpace(options.BaseUrl) ? LibspOptions.DefaultBaseUrl : options.BaseUrl.TrimEnd('/');
}
