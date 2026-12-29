using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Gateways;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Infrastructure;

/// <summary>
/// 云图核心网关（不含缓存的 <see cref="YunTuReaderInfoGateway"/>）测试：
/// 验证 LSP 查询条件、字段映射，以及上游失败/无数据/状态映射分支。
/// </summary>
public class YunTuGatewayTests
{
    [Fact]
    public async Task GetCardInfoAsync_QueriesLspByCardMacAndMapsToYunTuResponse()
    {
        // CardInfo 应使用 LSP type=1 和规范化卡号，并把 LSP 返回字段映射为云图结构。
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
        Assert.Equal("正常(1)", response.Data.Reason);
        Assert.Equal("202307050111", response.Data.ReaderId);
        Assert.Equal("0AAC68DE", response.Data.CardMac);
        Assert.Equal("刘轩彤", response.Data.UserName);
        Assert.Equal("女", response.Data.Gender);
        Assert.Equal("本专科生", response.Data.UserClass);
        Assert.Equal("管理科学学院", response.Data.Department);
    }

    [Fact]
    public async Task GetReaderInfoAsync_QueriesLspByReaderIdAndMapsToYunTuResponse()
    {
        // ReaderInfo 应使用 LSP type=2；
        // 响应 readerID 取 LSP 的 accountId，而不是请求里的 readerID。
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
        Assert.Equal("account-from-lsp", response.Data!.ReaderId);
        Assert.Equal("55345A24", response.Data.CardMac);
        Assert.Equal("蒋靖玟", response.Data.UserName);
        Assert.Equal("女", response.Data.Gender);
        Assert.Equal("本专科生", response.Data.UserClass);
        Assert.Equal("传播科学与艺术学院", response.Data.Department);
    }

    [Fact]
    public async Task GetReaderInfoAsync_WhenLspReturnsFailure_ReturnsYunTuFailure()
    {
        // 上游明确返回业务失败时透传错误码与消息，data 为 null。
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
        // 上游成功但 data 为空时返回统一“未查询到读者信息”失败。
        var lspGateway = new FakeReaderInfoGateway(new ReaderInfoQueryResult(true, 0, "操作成功", null));
        var gateway = new YunTuReaderInfoGateway(lspGateway);

        var response = await gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(1, response.Code);
        Assert.Equal("未查询到读者信息", response.Msg);
        Assert.Null(response.Data);
    }

    [Fact]
    public async Task GetReaderInfoAsync_WhenPatronStatusFrozen_MapsToStoppedWithCodeZero()
    {
        // 超星 patronStatus "3"（冻结）映射为云图停用(2)，且 status=2 时外层 code=0、msg="正常"。
        var lspGateway = new FakeReaderInfoGateway(CreateLspResult(new ReaderInfoDto
        {
            AccountId = "202302040428",
            UserBarcode = "2EF7615B",
            Name = "张子寒",
            Gender = "1",
            PatronStatus = "3",
            ExpirationDate = "2099-08-31",
            UserGroupName = "本专科生",
        }));
        var gateway = new YunTuReaderInfoGateway(lspGateway);

        var response = await gateway.GetReaderInfoAsync(ReaderId.Create("202302040428"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(0, response.Code);
        Assert.Equal("正常", response.Msg);
        Assert.NotNull(response.Data);
        Assert.Equal((int)UserStatus.停用, response.Data!.Status);
        Assert.Equal("冻结(3)", response.Data.Reason);
    }

    [Fact]
    public async Task GetReaderInfoAsync_WhenExpirationDateIsPast_ReturnsInvalidStatus()
    {
        // expirationDate 已过期时，即使 patronStatus 为 "1"（正常）也以失效(5)返回，code=1 且 msg 取 reason。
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

        Assert.Equal(1, response.Code);
        Assert.Equal("失效(1)", response.Msg);
        Assert.NotNull(response.Data);
        Assert.Equal((int)UserStatus.失效, response.Data!.Status);
        Assert.Equal("失效(1)", response.Data.Reason);
    }

    private static ReaderInfoQueryResult CreateLspResult(ReaderInfoDto data)
        => new(true, 0, "操作成功", data);

    /// <summary>测试替身：返回固定 LSP 结果，并记录最后一次查询条件。</summary>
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
