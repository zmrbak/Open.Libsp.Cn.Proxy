using System.Text.Json;
using System.Text.Json.Serialization;
using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Http;

/// <summary>
/// 解析 LSP 开放平台统一响应 JSON。
/// <para>
/// LSP 响应外层字段为 <c>{ success, errCode/errorCode, message, data }</c>；
/// 不同接口的错误码字段名可能不同，这里同时兼容 <c>errCode</c> 与 <c>errorCode</c>。
/// </para>
/// </summary>
public sealed class LibspApiResponseParser
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// 解析响应体为 <see cref="LibspApiResponse{T}"/>。
    /// </summary>
    /// <exception cref="LibspApiException">响应为空、JSON 无法解析或结构为空时抛出。</exception>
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

    /// <summary>LSP 响应外层信封模型。</summary>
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

        /// <summary>
        /// 优先取 errCode，其次 errorCode；都没有时根据 success 生成 0 或 -1。
        /// </summary>
        public int GetErrorCode() => ErrCode ?? ErrorCode ?? (Success ? 0 : -1);
    }
}
