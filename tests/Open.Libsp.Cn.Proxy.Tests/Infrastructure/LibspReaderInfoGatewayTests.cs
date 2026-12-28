using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Configuration;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Http;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Readers;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Infrastructure;

public class LibspReaderInfoGatewayTests
{
    private const string TokenJson = """
        {"access_token":"test-token","token_type":"bearer","expires_in":43199,"scope":"x"}
        """;

    private static (LibspReaderInfoGateway Gateway, StubHttpMessageHandler Handler) CreateGateway(
        Func<CapturedRequest, HttpResponseMessage> businessResponder)
    {
        var handler = new StubHttpMessageHandler(request =>
            request.Uri.Contains("/oauth/token")
                ? StubHttpMessageHandler.Json(TokenJson)
                : businessResponder(request));

        var httpClient = new HttpClient(handler);
        var options = Options.Create(new LibspOptions
        {
            BaseUrl = "https://open.libsp.cn",
            ClientId = "cid",
            ClientSecret = "secret",
        });

        var tokenProvider = new LibspTokenProvider(
            new LibspOAuthClient(httpClient, options, new LibspTokenResponseParser()),
            new LibspTokenStore());
        var apiClient = new LibspApiClient(
            httpClient,
            tokenProvider,
            options,
            new LibspApiResponseParser());
        var gateway = new LibspReaderInfoGateway(apiClient);

        return (gateway, handler);
    }

    [Fact]
    public async Task GetBasicInfoAsync_SendsBearerTokenAndMapsResponse()
    {
        var (gateway, handler) = CreateGateway(_ => StubHttpMessageHandler.Json("""
            {
              "success": true,
              "message": "操作成功",
              "errCode": 0,
              "data": {
                "userId": 12645,
                "accountId": "admin",
                "name": "管理员",
                "patronStatus": "1",
                "deposit": 0,
                "userAttrs": { "unit": "测试单位", "collegeClass": "测试班级" },
                "userAddresses": [
                  { "addressId": 1, "address": "玄武区珠江路", "defaultFlag": "1" }
                ]
              }
            }
            """));

        var result = await gateway.GetBasicInfoAsync(ReaderQuery.Create("3", "12645", "0000000000", true), TestContext.Current.CancellationToken);

        Assert.True(result.Success);
        Assert.Equal(0, result.ErrorCode);
        Assert.Equal("操作成功", result.Message);
        Assert.NotNull(result.Data);
        Assert.Equal(12645, result.Data!.UserId);
        Assert.Equal("admin", result.Data.AccountId);
        Assert.Equal("管理员", result.Data.Name);
        Assert.Equal("测试单位", result.Data.UserAttrs!.Unit);
        Assert.Equal("测试班级", result.Data.UserAttrs.CollegeClass);
        var address = Assert.Single(result.Data.UserAddresses!);
        Assert.Equal("玄武区珠江路", address.Address);
        Assert.Equal("1", address.DefaultFlag);

        var businessRequest = handler.Requests[^1];
        Assert.Equal("POST", businessRequest.Method);
        Assert.Equal("https://open.libsp.cn/open/fu/userinfo/basicinfo/", businessRequest.Uri);
        Assert.Equal("Bearer test-token", businessRequest.Headers["Authorization"]);
        Assert.Contains("application/json", businessRequest.Headers["Content-Type"]);

        using var body = JsonDocument.Parse(businessRequest.Body);
        Assert.Equal("3", body.RootElement.GetProperty("type").GetString());
        Assert.Equal("12645", body.RootElement.GetProperty("fieldValue").GetString());
        Assert.Equal("0000000000", body.RootElement.GetProperty("libCode").GetString());
        Assert.True(body.RootElement.GetProperty("containAttr").GetBoolean());
    }

    [Fact]
    public async Task GetBasicInfoAsync_WithErrorCodeAlias_ReturnsUpstreamFailure()
    {
        var (gateway, _) = CreateGateway(_ => StubHttpMessageHandler.Json("""
            {"success": false, "errorCode": 1001, "message": "读者信息不存在", "data": null}
            """));

        var result = await gateway.GetBasicInfoAsync(ReaderQuery.Create("1", "card-1", null, false), TestContext.Current.CancellationToken);

        Assert.False(result.Success);
        Assert.Equal(1001, result.ErrorCode);
        Assert.Equal("读者信息不存在", result.Message);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task GetBasicInfoAsync_WhenUnauthorized_RefreshesTokenAndRetries()
    {
        var businessCalls = 0;
        var (gateway, handler) = CreateGateway(_ =>
        {
            businessCalls++;
            return businessCalls == 1
                ? StubHttpMessageHandler.Json("{}", HttpStatusCode.Unauthorized)
                : StubHttpMessageHandler.Json("""{"success":true,"errCode":0,"message":"ok","data":{"userId":1}}""");
        });

        var result = await gateway.GetBasicInfoAsync(ReaderQuery.Create("1", "card-1", null, false), TestContext.Current.CancellationToken);

        Assert.True(result.Success);
        Assert.Equal(1, result.Data!.UserId);
        Assert.Equal(2, businessCalls);
        Assert.Equal(2, handler.Requests.Count(request => request.Uri.Contains("/oauth/token")));
        Assert.Equal(2, handler.Requests.Count(request => request.Uri.EndsWith("/open/fu/userinfo/basicinfo/")));

        var businessRequest = handler.Requests[^1];
        Assert.DoesNotContain("libCode", businessRequest.Body);
    }
}
