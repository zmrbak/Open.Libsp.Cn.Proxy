using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Gateways;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Infrastructure;

public class YunTuGatewayTests
{
    [Fact]
    public async Task GetCardInfoAsync_QueriesLspByCardMacAndMapsToYunTuResponse()
    {
        var lspGateway = new FakeReaderInfoGateway(CreateLspResult(new ReaderInfoDto
        {
            UserId = 1001,
            AccountId = "202307050111",
            UserBarcode = "0AAC68DE",
            Name = "刘轩彤",
            Gender = "1",
            PatronStatus = "1",
            UserGroupName = "本专科生",
            UserAttrs = new ReaderAttributesDto { CollegeDept = "管理科学学院" },
        }));
        var gateway = new YunTuReaderInfoGateway(lspGateway);

        var response = await gateway.GetCardInfoAsync(CardMac.Create("AAC68DE"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(lspGateway.LastQuery);
        Assert.Equal("1", lspGateway.LastQuery!.Type);
        Assert.Equal("0AAC68DE", lspGateway.LastQuery.FieldValue);
        Assert.Null(lspGateway.LastQuery.LibCode);
        Assert.True(lspGateway.LastQuery.ContainAttr);

        Assert.Equal(0, response.Code);
        Assert.Equal("正常", response.Msg);
        Assert.NotNull(response.Data);
        Assert.Equal(0, response.Data!.Status);
        Assert.Equal("正常", response.Data.Reason);
        Assert.Equal("202307050111", response.Data.ReaderID);
        Assert.Equal("0AAC68DE", response.Data.CardMac);
        Assert.Equal("刘轩彤", response.Data.UserName);
        Assert.Equal("女", response.Data.Gender);
        Assert.Equal("本专科生", response.Data.UserClass);
        Assert.Equal("管理科学学院", response.Data.Department);
    }

    [Fact]
    public async Task GetReaderInfoAsync_QueriesLspByReaderIdAndMapsToYunTuResponse()
    {
        var lspGateway = new FakeReaderInfoGateway(CreateLspResult(new ReaderInfoDto
        {
            UserId = 1002,
            AccountId = "account-from-lsp",
            UserBarcode = "55345A24",
            Name = "蒋靖玟",
            Gender = "1",
            PatronStatus = "1",
            UserGroupName = "本专科生",
            UserAttrs = new ReaderAttributesDto { CollegeDept = "传播科学与艺术学院" },
        }));
        var gateway = new YunTuReaderInfoGateway(lspGateway);

        var response = await gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(lspGateway.LastQuery);
        Assert.Equal("2", lspGateway.LastQuery!.Type);
        Assert.Equal("202510130308", lspGateway.LastQuery.FieldValue);
        Assert.True(lspGateway.LastQuery.ContainAttr);

        Assert.Equal(0, response.Code);
        Assert.Equal("正常", response.Msg);
        Assert.NotNull(response.Data);
        Assert.Equal("account-from-lsp", response.Data!.ReaderID);
        Assert.Equal("55345A24", response.Data.CardMac);
        Assert.Equal("蒋靖玟", response.Data.UserName);
        Assert.Equal("女", response.Data.Gender);
        Assert.Equal("本专科生", response.Data.UserClass);
        Assert.Equal("传播科学与艺术学院", response.Data.Department);
    }

    [Fact]
    public async Task GetReaderInfoAsync_WhenLspReturnsFailure_ReturnsYunTuFailure()
    {
        var lspGateway = new FakeReaderInfoGateway(new ReaderInfoQueryResult(false, 1001, "读者信息不存在", null));
        var gateway = new YunTuReaderInfoGateway(lspGateway);

        var response = await gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(1001, response.Code);
        Assert.Equal("读者信息不存在", response.Msg);
        Assert.Null(response.Data);
    }

    [Fact]
    public async Task GetReaderInfoAsync_WhenLspReturnsSuccessWithoutData_ReturnsNotFoundFailure()
    {
        var lspGateway = new FakeReaderInfoGateway(new ReaderInfoQueryResult(true, 0, "操作成功", null));
        var gateway = new YunTuReaderInfoGateway(lspGateway);

        var response = await gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(1, response.Code);
        Assert.Equal("未查询到读者信息", response.Msg);
        Assert.Null(response.Data);
    }

    [Fact]
    public async Task GetReaderInfoAsync_WhenPatronStatusNormal_IgnoresExpirationDate()
    {
        var lspGateway = new FakeReaderInfoGateway(CreateLspResult(new ReaderInfoDto
        {
            AccountId = "60202200776",
            UserBarcode = "1039163F",
            Name = "陈玉珍",
            Gender = "1",
            PatronStatus = "1",
            ExpirationDate = "2000-01-01",
            UserGroupName = "其他人员",
        }));
        var gateway = new YunTuReaderInfoGateway(lspGateway);

        var response = await gateway.GetReaderInfoAsync(ReaderId.Create("60202200776"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(0, response.Code);
        Assert.Equal("正常", response.Msg);
        Assert.NotNull(response.Data);
        Assert.Equal((int)UserStatus.正常, response.Data!.Status);
        Assert.Equal("正常", response.Data.Reason);
    }

    private static ReaderInfoQueryResult CreateLspResult(ReaderInfoDto data)
        => new(true, 0, "操作成功", data);

    private sealed class FakeReaderInfoGateway : IReaderInfoGateway
    {
        private readonly ReaderInfoQueryResult _result;

        public FakeReaderInfoGateway(ReaderInfoQueryResult result)
        {
            _result = result;
        }

        public ReaderQuery? LastQuery { get; private set; }

        public Task<ReaderInfoQueryResult> GetBasicInfoAsync(
            ReaderQuery query,
            CancellationToken cancellationToken = default)
        {
            LastQuery = query;
            return Task.FromResult(_result);
        }
    }
}
