namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Configuration;

public sealed class LibspOptions
{
    public const string SectionName = "OpenLibspCn";

    public const string DefaultBaseUrl = "https://open.libsp.cn";

    public string BaseUrl { get; set; } = DefaultBaseUrl;

    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    public string Scope { get; set; } = "x";
}
