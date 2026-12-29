namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Configuration;

/// <summary>
/// LSP 开放平台连接与认证配置。
/// <para>
/// 由 <c>appsettings.json</c> 的 <c>OpenLibspCn</c> 节点绑定，
/// 生产环境建议通过环境变量（如 <c>OpenLibspCn__ClientId</c>）或 User Secrets 注入凭据。
/// </para>
/// </summary>
public sealed class LibspOptions
{
    /// <summary>配置节名称。</summary>
    public const string SectionName = "OpenLibspCn";

    /// <summary>LSP 开放平台默认地址。</summary>
    public const string DefaultBaseUrl = "https://open.libsp.cn";

    /// <summary>LSP 开放平台基础地址。</summary>
    public string BaseUrl { get; set; } = DefaultBaseUrl;

    /// <summary>OAuth 应用 ClientId。</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>OAuth 应用 ClientSecret。</summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>OAuth Scope，默认 <c>x</c>（对应 LSP 开放平台约定）。</summary>
    public string Scope { get; set; } = "x";
}
