using System.Text.Json;
using System.Text.Json.Serialization;
using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;

/// <summary>
/// 解析 LSP OAuth token 接口响应。
/// 将 HTTP 错误、JSON 解析错误与缺少 access_token 的情况统一转换为
/// <see cref="LibspApiException"/>。
/// </summary>
public sealed class LibspTokenResponseParser
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// 解析 token 响应体与 HTTP 状态码。
    /// </summary>
    /// <param name="body">响应 JSON 文本。</param>
    /// <param name="statusCode">HTTP 状态码。</param>
    /// <returns>包含 access_token 与绝对过期时间的令牌对象。</returns>
    /// <exception cref="LibspApiException">状态非 2xx、无法解析或缺少 token 时抛出。</exception>
    public LibspToken Parse(string body, int statusCode)
    {
        if (statusCode is < 200 or >= 300)
        {
            throw new LibspApiException($"获取 LSP access_token 失败（HTTP {statusCode}）。", statusCode);
        }

        TokenResponse? token;
        try
        {
            token = JsonSerializer.Deserialize<TokenResponse>(body, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new LibspApiException("LSP 认证接口返回内容无法解析。", statusCode, ex);
        }

        if (token is null || string.IsNullOrWhiteSpace(token.AccessToken))
        {
            throw new LibspApiException("LSP 认证接口未返回 access_token。", statusCode);
        }

        // expires_in 缺省或非正数时按 1 小时兜底，避免立即过期反复刷新。
        var expiresIn = token.ExpiresIn > 0 ? token.ExpiresIn : 3600;
        return new LibspToken(token.AccessToken, DateTimeOffset.UtcNow.AddSeconds(expiresIn));
    }

    /// <summary>
    /// LSP token 响应 DTO（仅保留本服务需要的字段）。
    /// </summary>
    private sealed class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }

        [JsonPropertyName("token_type")]
        public string? TokenType { get; set; }

        [JsonPropertyName("expires_in")]
        public long ExpiresIn { get; set; }

        [JsonPropertyName("scope")]
        public string? Scope { get; set; }

        [JsonPropertyName("groupCode")]
        public string? GroupCode { get; set; }

        [JsonPropertyName("mappingPath")]
        public string? MappingPath { get; set; }

        [JsonPropertyName("jti")]
        public string? Jti { get; set; }
    }
}
