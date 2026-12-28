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

public sealed class LibspApiClient
{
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

    public async Task<LibspApiResponse<T>> PostAsync<T>(
        string relativePath,
        object payload,
        CancellationToken cancellationToken = default)
    {
        var requestUri = LibspApiEndpoints.BuildUri(_options, relativePath);
        var body = JsonSerializer.Serialize(payload, payload.GetType(), JsonOptions);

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
                throw new LibspApiException("请求 LSP 接口超时。", null, ex);
            }

            using (response)
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized && attempt == 0)
                {
                    _tokenProvider.Invalidate();
                    continue;
                }

                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
                return _responseParser.Parse<T>(responseBody, (int)response.StatusCode);
            }
        }

        throw new LibspApiException("LSP 接口认证失败。", 401);
    }
}
