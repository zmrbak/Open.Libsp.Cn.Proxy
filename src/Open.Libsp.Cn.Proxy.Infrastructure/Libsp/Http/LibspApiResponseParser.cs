using System.Text.Json;
using System.Text.Json.Serialization;
using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Http;

public sealed class LibspApiResponseParser
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public LibspApiResponse<T> Parse<T>(string body, int statusCode)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new LibspApiException($"LSP 接口返回空响应（HTTP {statusCode}）。", statusCode);
        }

        LibspApiEnvelope<T>? envelope;
        try
        {
            envelope = JsonSerializer.Deserialize<LibspApiEnvelope<T>>(body, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new LibspApiException("LSP 接口返回内容无法解析。", statusCode, ex);
        }

        if (envelope is null)
        {
            throw new LibspApiException("LSP 接口返回内容为空。", statusCode);
        }

        return new LibspApiResponse<T>(
            envelope.Success,
            envelope.GetErrorCode(),
            envelope.Message,
            envelope.Data);
    }

    private sealed class LibspApiEnvelope<T>
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("errCode")]
        public int? ErrCode { get; set; }

        [JsonPropertyName("errorCode")]
        public int? ErrorCode { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("data")]
        public T? Data { get; set; }

        public int GetErrorCode() => ErrCode ?? ErrorCode ?? (Success ? 0 : -1);
    }
}
