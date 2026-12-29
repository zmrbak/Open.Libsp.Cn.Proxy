using Microsoft.Extensions.Options;
using Open.Libsp.Cn.Proxy.Application.Common;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Configuration;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Infrastructure;

/// <summary>
/// LSP OAuth Token 获取与缓存测试：
/// 验证 client_credentials 请求格式、缓存复用、凭据缺失与上游错误处理。
/// </summary>
public class LibspTokenProviderTests
{
    private static LibspOptions CreateOptions() => new()
    {
        BaseUrl = "https://open.libsp.cn/", // 末尾故意带斜杠，验证拼接时会 trim。
        ClientId = "cid",
        ClientSecret = "secret",
    };

    private static LibspTokenProvider CreateProvider(HttpClient httpClient, LibspOptions options)
        => new(
            new LibspOAuthClient(httpClient, Options.Create(options), new LibspTokenResponseParser()),
            new LibspTokenStore());

    [Fact]
    public async Task GetAccessTokenAsync_CallsOAuthAndCachesToken()
    {
        // 首次调用请求 /oauth/token，第二次命中内存缓存；同时校验请求方法、URL 参数和自定义请求头。
        var handler = new StubHttpMessageHandler(_ => StubHttpMessageHandler.Json("""
            {
              "access_token": "token-1",
              "token_type": "bearer",
              "expires_in": 43199,
              "scope": "x",
              "groupCode": "0000000000",
              "mappingPath": "njt",
              "jti": "jti-1"
            }
            """));
        var provider = CreateProvider(new HttpClient(handler), CreateOptions());

        var first = await provider.GetAccessTokenAsync(TestContext.Current.CancellationToken);
        var second = await provider.GetAccessTokenAsync(TestContext.Current.CancellationToken);

        Assert.Equal("token-1", first);
        Assert.Equal(first, second);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("GET", request.Method);
        Assert.StartsWith("https://open.libsp.cn/oauth/token?", request.Uri);
        Assert.Contains("grant_type=client_credentials", request.Uri);
        Assert.Contains("scope=x", request.Uri);
        Assert.Contains("client_id=cid", request.Uri);
        Assert.Contains("client_secret=secret", request.Uri);
        Assert.Equal("XMLHttpRequest", request.Headers["X-Requested-With"]);
        Assert.Contains("application/json", request.Headers["Content-Type"]);
        Assert.Contains("UTF-8", request.Headers["Content-Type"], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetAccessTokenAsync_WhenClientCredentialsMissing_ThrowsLibspApiException()
    {
        // 未配置 ClientId/ClientSecret 时应抛 ErrorCode=500 的 LibspApiException，且不发起任何 HTTP 请求。
        var handler = new StubHttpMessageHandler(_ => throw new InvalidOperationException("不应发起 HTTP 请求"));
        var provider = CreateProvider(new HttpClient(handler), new LibspOptions());

        var exception = await Assert.ThrowsAsync<LibspApiException>(() => provider.GetAccessTokenAsync(TestContext.Current.CancellationToken));

        Assert.Equal(500, exception.ErrorCode);
        Assert.Contains("ClientId", exception.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task GetAccessTokenAsync_WhenUpstreamReturnsError_ThrowsLibspApiException()
    {
        // 上游返回 401 时应抛出携带该状态码的 LibspApiException。
        var handler = new StubHttpMessageHandler(_ => StubHttpMessageHandler.Json("""{"error":"invalid_client"}""", System.Net.HttpStatusCode.Unauthorized));
        var provider = CreateProvider(new HttpClient(handler), CreateOptions());

        var exception = await Assert.ThrowsAsync<LibspApiException>(() => provider.GetAccessTokenAsync(TestContext.Current.CancellationToken));

        Assert.Equal(401, exception.ErrorCode);
    }
}
