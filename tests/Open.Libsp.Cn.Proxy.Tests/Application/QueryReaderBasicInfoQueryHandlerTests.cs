using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;
using Open.Libsp.Cn.Proxy.Domain.Common;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Application;

public class QueryReaderBasicInfoQueryHandlerTests
{
    [Fact]
    public async Task Handle_CallsGatewayWithDomainQueryAndReturnsResponse()
    {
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
        var gateway = new FakeReaderInfoGateway(new ReaderInfoQueryResult(true, 0, "ok", null));
        var handler = new QueryReaderBasicInfoQueryHandler(gateway);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.Handle(new QueryReaderBasicInfoQuery("9", "12645", null, false), CancellationToken.None));

        Assert.Null(gateway.LastQuery);
    }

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
