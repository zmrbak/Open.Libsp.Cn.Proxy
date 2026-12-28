using System.Text;
using Microsoft.Extensions.Options;
using Open.Libsp.Cn.Proxy.Application.Common;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Configuration;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Endpoints;

namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;

public sealed class LibspOAuthClient
{
    private readonly HttpClient _httpClient;
    private readonly LibspOptions _options;
    private readonly LibspTokenResponseParser _responseParser;

    public LibspOAuthClient(
        HttpClient httpClient,
        IOptions<LibspOptions> options,
        LibspTokenResponseParser responseParser)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _responseParser = responseParser;
    }

    public async Task<LibspToken> GetTokenAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ClientId) || string.IsNullOrWhiteSpace(_options.ClientSecret))
        {
            throw new LibspApiException("未配置 OpenLibspCn:ClientId 或 OpenLibspCn:ClientSecret。", 500);
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, LibspApiEndpoints.BuildOAuthTokenUri(_options))
        {
            Content = new StringContent(string.Empty, Encoding.UTF8, "application/json"),
        };
        request.Content.Headers.ContentType!.CharSet = "UTF-8";
        request.Headers.TryAddWithoutValidation("X-Requested-With", "XMLHttpRequest");

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            throw new LibspApiException("请求 LSP 认证接口失败。", null, ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new LibspApiException("请求 LSP 认证接口超时。", null, ex);
        }

        using (response)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return _responseParser.Parse(body, (int)response.StatusCode);
        }
    }
}
