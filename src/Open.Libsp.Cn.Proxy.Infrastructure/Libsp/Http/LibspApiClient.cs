using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Open.Libsp.Cn.Proxy.Application.Common;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Configuration;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Endpoints;

namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Http;

/// <summary>
/// 带 OAuth Bearer 认证的 LSP POST 客户端。
/// <para>
/// 负责：
/// <list type="bullet">
///   <item><description>获取并自动附带 access_token；</description></item>
///   <item><description>统一 JSON 序列化与 LSP 请求头；</description></item>
///   <item><description>收到 401 时清除缓存 token 并重试一次；</description></item>
///   <item><description>把网络异常/超时转换为 <see cref="LibspApiException"/>。</description></item>
/// </list>
/// </para>
/// </summary>
public sealed class LibspApiClient
{
    /// <summary>请求体序列化配置：忽略 null 字段，避免把可选参数以 null 发送。</summary>
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly HttpClient _httpClient;
    private readonly LibspTokenProvider _tokenProvider;
    private readonly LibspOptions _options;
    private readonly LibspApiResponseParser _responseParser;

    public LibspApiClient(
        HttpClient httpClient,
        LibspTokenProvider tokenProvider,
        IOptions<LibspOptions> options,
        LibspApiResponseParser responseParser)
    {
        _httpClient = httpClient;
        _tokenProvider = tokenProvider;
        _options = options.Value;
        _responseParser = responseParser;
    }

    /// <summary>
    /// 向指定 LSP 相对路径发送 JSON POST 请求并解析统一响应。
    /// </summary>
    /// <param name="relativePath">LSP 接口相对路径（如 <c>/open/fu/userinfo/basicinfo/</c>）。</param>
    /// <param name="payload">请求体对象。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    public async Task<LibspApiResponse<T>> PostAsync<T>(
        string relativePath,
        object payload,
        CancellationToken cancellationToken = default)
    {
        var requestUri = LibspApiEndpoints.BuildUri(_options, relativePath);
        // 使用运行时类型序列化，确保匿名对象/私有 record 也能按声明属性正确输出。
        var body = JsonSerializer.Serialize(payload, payload.GetType(), JsonOptions);

        // 最多尝试两次：首次使用当前 token；若返回 401 则刷新 token 后再试一次。
        for (var attempt = 0; attempt < 2; attempt++)
        {
            var accessToken = await _tokenProvider.GetAccessTokenAsync(cancellationToken);

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.TryAddWithoutValidation("X-Requested-With", "XMLHttpRequest");

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.SendAsync(request, cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                throw new LibspApiException("请求 LSP 接口失败。", null, ex);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                // 非调用方取消导致的 TaskCanceledException 通常是 HttpClient 超时。
                throw new LibspApiException("请求 LSP 接口超时。", null, ex);
            }

            using (response)
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized && attempt == 0)
                {
                    // token 可能已失效：清空本地缓存，下一轮循环重新获取 token 后重试。
                    _tokenProvider.Invalidate();
                    continue;
                }

                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
                return _responseParser.Parse<T>(responseBody, (int)response.StatusCode);
            }
        }

        // 理论上第二轮循环必然返回或抛异常；仅在重试后仍为 401 时（不会走到这里）的兜底。
        throw new LibspApiException("LSP 接口认证失败。", 401);
    }
}
