using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;
using Open.Libsp.Cn.Proxy.Domain.Common;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Application;

/// <summary>
/// 原生 LSP 读者基础信息查询 Handler 的单元测试。
/// 验证 Handler 会把请求转换为领域查询并调用网关，以及非法输入在调用网关前即失败。
/// </summary>
public class QueryReaderBasicInfoQueryHandlerTests
{
    [Fact]
    public async Task Handle_CallsGatewayWithDomainQueryAndReturnsResponse()
    {
        // 网关返回成功数据时，Handler 应透传数据并把请求字段转换为 ReaderQuery。
        var gateway = new FakeReaderInfoGateway(new ReaderInfoQueryResult(
            true,
            0,
            "操作成功",
            new ReaderInfoDto
            {
                UserId = 12645,
                Name = "管理员",
                UserAttrs = new ReaderAttributesDto { Unit = "测试单位" },
            }));
        var handler = new QueryReaderBasicInfoQueryHandler(gateway);

        var response = await handler.Handle(
            new QueryReaderBasicInfoQuery("3", "12645", "0000000000", true),
            CancellationToken.None);

        Assert.True(response.Success);
        Assert.Equal(0, response.ErrCode);
        Assert.Equal("操作成功", response.Message);
        Assert.Equal(12645, response.Data!.UserId);
        Assert.Equal("测试单位", response.Data.UserAttrs!.Unit);

        Assert.NotNull(gateway.LastQuery);
        Assert.Equal("3", gateway.LastQuery!.Type);
        Assert.Equal("12645", gateway.LastQuery.FieldValue);
        Assert.Equal("0000000000", gateway.LastQuery.LibCode);
        Assert.True(gateway.LastQuery.ContainAttr);
    }

    [Fact]
    public async Task Handle_WithInvalidQuery_ThrowsDomainException_WithoutCallingGateway()
    {
        // type=9 不合法：领域值对象构造失败，网关不应被调用。
        var gateway = new FakeReaderInfoGateway(new ReaderInfoQueryResult(true, 0, "ok", null));
        var handler = new QueryReaderBasicInfoQueryHandler(gateway);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.Handle(new QueryReaderBasicInfoQuery("9", "12645", null, false), CancellationToken.None));

        Assert.Null(gateway.LastQuery);
    }

    /// <summary>测试替身：返回预设结果，并记录最后一次收到的查询条件。</summary>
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
