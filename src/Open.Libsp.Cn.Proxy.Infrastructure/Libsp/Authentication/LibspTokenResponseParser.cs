using System.Text.Json;
using System.Text.Json.Serialization;
using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;

public sealed class LibspTokenResponseParser
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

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

        var expiresIn = token.ExpiresIn > 0 ? token.ExpiresIn : 3600;
        return new LibspToken(token.AccessToken, DateTimeOffset.UtcNow.AddSeconds(expiresIn));
    }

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
