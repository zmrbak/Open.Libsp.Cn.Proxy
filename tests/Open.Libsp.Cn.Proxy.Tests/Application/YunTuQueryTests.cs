using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetCardInfo;
using Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetReaderInfo;
using Open.Libsp.Cn.Proxy.Domain.Common;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Application;

public class YunTuQueryTests
{
    private readonly GetCardInfoQueryValidator _cardInfoValidator = new();
    private readonly GetReaderInfoQueryValidator _readerInfoValidator = new();

    [Fact]
    public async Task Validators_PassForValidQueries()
    {
        var cardResult = await _cardInfoValidator.ValidateAsync(new GetCardInfoQuery("AAC68DE"), TestContext.Current.CancellationToken);
        var readerResult = await _readerInfoValidator.ValidateAsync(new GetReaderInfoQuery("202510130308"), TestContext.Current.CancellationToken);

        Assert.True(cardResult.IsValid);
        Assert.True(readerResult.IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CardInfoValidator_RejectsBlankCardMac(string? cardMac)
    {
        var result = await _cardInfoValidator.ValidateAsync(new GetCardInfoQuery(cardMac), TestContext.Current.CancellationToken);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetCardInfoQuery.CardMac));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ReaderInfoValidator_RejectsBlankReaderId(string? readerId)
    {
        var result = await _readerInfoValidator.ValidateAsync(new GetReaderInfoQuery(readerId), TestContext.Current.CancellationToken);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetReaderInfoQuery.ReaderID));
    }

    [Fact]
    public async Task GetCardInfoHandler_CallsGatewayWithCardMacAndReturnsResponse()
    {
        var gateway = new FakeYunTuGateway(CreateSuccessResponse());
        var handler = new GetCardInfoQueryHandler(gateway);

        var response = await handler.Handle(new GetCardInfoQuery("  AAC68DE "), CancellationToken.None);

        Assert.Equal(0, response.Code);
        Assert.Equal("正常", response.Msg);
        Assert.Equal("202307050111", response.Data!.ReaderID);
        Assert.Equal("AAC68DE", gateway.LastCardMac?.Value);
        Assert.True(gateway.LastUseCache);
        Assert.Null(gateway.LastReaderId);
    }

    [Fact]
    public async Task GetReaderInfoHandler_CallsGatewayWithReaderIdAndReturnsResponse()
    {
        var gateway = new FakeYunTuGateway(CreateSuccessResponse());
        var handler = new GetReaderInfoQueryHandler(gateway);

        var response = await handler.Handle(new GetReaderInfoQuery(" 202510130308 "), CancellationToken.None);

        Assert.Equal(0, response.Code);
        Assert.Equal("正常", response.Msg);
        Assert.Equal("202510130308", gateway.LastReaderId?.Value);
        Assert.True(gateway.LastUseCache);
        Assert.Null(gateway.LastCardMac);
    }

    [Fact]
    public async Task Handlers_PassUseCacheFalseToGateway()
    {
        var gateway = new FakeYunTuGateway(CreateSuccessResponse());
        var cardHandler = new GetCardInfoQueryHandler(gateway);
        var readerHandler = new GetReaderInfoQueryHandler(gateway);

        await cardHandler.Handle(new GetCardInfoQuery("AAC68DE", UseCache: false), CancellationToken.None);
        Assert.False(gateway.LastUseCache);

        await readerHandler.Handle(new GetReaderInfoQuery("202510130308", UseCache: false), CancellationToken.None);
        Assert.False(gateway.LastUseCache);
    }

    [Fact]
    public async Task Handlers_WithBlankInput_ThrowDomainException_WithoutCallingGateway()
    {
        var gateway = new FakeYunTuGateway(CreateSuccessResponse());
        var cardHandler = new GetCardInfoQueryHandler(gateway);
        var readerHandler = new GetReaderInfoQueryHandler(gateway);

        await Assert.ThrowsAsync<DomainException>(() => cardHandler.Handle(new GetCardInfoQuery(""), CancellationToken.None));
        await Assert.ThrowsAsync<DomainException>(() => readerHandler.Handle(new GetReaderInfoQuery(""), CancellationToken.None));

        Assert.Null(gateway.LastCardMac);
        Assert.Null(gateway.LastReaderId);
    }

    private static YunTuResponse<YunTuReaderDto> CreateSuccessResponse()
        => new(0, "正常", new YunTuReaderDto
        {
            Status = 0,
            Reason = "正常",
            ReaderID = "202307050111",
            CardMac = "0AAC68DE",
            UserName = "刘轩彤",
            Gender = "女",
            UserClass = "本专科生",
            Department = "管理科学学院",
        });

    private sealed class FakeYunTuGateway : IYunTuGateway
    {
        private readonly YunTuResponse<YunTuReaderDto> _response;

        public FakeYunTuGateway(YunTuResponse<YunTuReaderDto> response)
        {
            _response = response;
        }

        public CardMac? LastCardMac { get; private set; }

        public ReaderId? LastReaderId { get; private set; }

        public bool? LastUseCache { get; private set; }

        public Task<YunTuResponse<YunTuReaderDto>> GetCardInfoAsync(
            CardMac cardMac,
            bool useCache = true,
            CancellationToken cancellationToken = default)
        {
            LastCardMac = cardMac;
            LastUseCache = useCache;
            return Task.FromResult(_response);
        }

        public Task<YunTuResponse<YunTuReaderDto>> GetReaderInfoAsync(
            ReaderId readerId,
            bool useCache = true,
            CancellationToken cancellationToken = default)
        {
            LastReaderId = readerId;
            LastUseCache = useCache;
            return Task.FromResult(_response);
        }
    }
}
