using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Caching;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Infrastructure;

public class YunTuCachedGatewayTests
{
    [Fact]
    public async Task GetCardInfoAsync_CachesSuccessfulResponse_AndNormalizesCacheKey()
    {
        var inner = new FakeInnerGateway(CreateSuccessResponse("202307050111"));
        var cache = new FakeCache();
        var gateway = new CachedYunTuReaderInfoGateway(inner, cache);

        var first = await gateway.GetCardInfoAsync(CardMac.Create("AAC68DE"), cancellationToken: TestContext.Current.CancellationToken);
        var second = await gateway.GetCardInfoAsync(CardMac.Create("0AAC68DE"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(1, inner.CardInfoCalls);
        Assert.Equal(1, cache.SetCount);
        Assert.Same(first, second);
    }

    [Fact]
    public async Task GetReaderInfoAsync_WhenUseCacheFalse_SkipsReadButWritesCache()
    {
        var inner = new FakeInnerGateway(CreateSuccessResponse("202510130308"));
        var cache = new FakeCache();
        var gateway = new CachedYunTuReaderInfoGateway(inner, cache);

        await gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), useCache: false, cancellationToken: TestContext.Current.CancellationToken);
        await gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), useCache: false, cancellationToken: TestContext.Current.CancellationToken);
        await gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(2, inner.ReaderInfoCalls);
        Assert.Equal(2, cache.SetCount);
    }

    [Fact]
    public async Task GetReaderInfoAsync_CachesSuccessfulResponse()
    {
        var inner = new FakeInnerGateway(CreateSuccessResponse("202510130308"));
        var cache = new FakeCache();
        var gateway = new CachedYunTuReaderInfoGateway(inner, cache);

        var first = await gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), cancellationToken: TestContext.Current.CancellationToken);
        var second = await gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(1, inner.ReaderInfoCalls);
        Assert.Equal(1, cache.SetCount);
        Assert.Same(first, second);
    }

    [Fact]
    public async Task GetReaderInfoAsync_ConcurrentCacheMiss_CallsInnerGatewayOnce()
    {
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var inner = new FakeInnerGateway(CreateSuccessResponse("202510130308"), gate);
        var cache = new FakeCache();
        var gateway = new CachedYunTuReaderInfoGateway(inner, cache);

        var firstTask = gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), cancellationToken: TestContext.Current.CancellationToken);
        await inner.Started.Task;
        var secondTask = gateway.GetReaderInfoAsync(ReaderId.Create("202510130308"), cancellationToken: TestContext.Current.CancellationToken);
        await Task.Delay(50, TestContext.Current.CancellationToken);
        gate.SetResult(true);

        var results = await Task.WhenAll(firstTask, secondTask);

        Assert.Equal(1, inner.ReaderInfoCalls);
        Assert.Equal(1, cache.SetCount);
        Assert.Same(results[0], results[1]);
    }

    [Fact]
    public async Task GetReaderInfoAsync_WhenResponseHasNoData_DoesNotCache()
    {
        var inner = new FakeInnerGateway(new YunTuResponse<YunTuReaderDto>(1, "未查询到读者信息", null));
        var cache = new FakeCache();
        var gateway = new CachedYunTuReaderInfoGateway(inner, cache);

        await gateway.GetReaderInfoAsync(ReaderId.Create("999999999999"), cancellationToken: TestContext.Current.CancellationToken);
        await gateway.GetReaderInfoAsync(ReaderId.Create("999999999999"), cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(2, inner.ReaderInfoCalls);
        Assert.Equal(0, cache.SetCount);
    }

    private static YunTuResponse<YunTuReaderDto> CreateSuccessResponse(string readerId)
        => new(0, "正常", new YunTuReaderDto { Status = 0, Reason = "正常", ReaderID = readerId });

    private sealed class FakeInnerGateway : IYunTuGateway
    {
        private readonly YunTuResponse<YunTuReaderDto> _response;
        private readonly TaskCompletionSource<bool>? _gate;

        public FakeInnerGateway(YunTuResponse<YunTuReaderDto> response, TaskCompletionSource<bool>? gate = null)
        {
            _response = response;
            _gate = gate;
        }

        public TaskCompletionSource<bool> Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public int CardInfoCalls { get; private set; }

        public int ReaderInfoCalls { get; private set; }

        public async Task<YunTuResponse<YunTuReaderDto>> GetCardInfoAsync(
            CardMac cardMac,
            bool useCache = true,
            CancellationToken cancellationToken = default)
        {
            CardInfoCalls++;
            Started.TrySetResult(true);
            if (_gate is not null)
            {
                await _gate.Task;
            }

            return _response;
        }

        public async Task<YunTuResponse<YunTuReaderDto>> GetReaderInfoAsync(
            ReaderId readerId,
            bool useCache = true,
            CancellationToken cancellationToken = default)
        {
            ReaderInfoCalls++;
            Started.TrySetResult(true);
            if (_gate is not null)
            {
                await _gate.Task;
            }

            return _response;
        }
    }

    private sealed class FakeCache : IYunTuReaderCache
    {
        private readonly Dictionary<string, YunTuResponse<YunTuReaderDto>> _items = [];

        public int SetCount { get; private set; }

        public YunTuResponse<YunTuReaderDto>? Get(string key)
            => _items.TryGetValue(key, out var value) ? value : null;

        public void Set(string key, YunTuResponse<YunTuReaderDto> response)
        {
            SetCount++;
            _items[key] = response;
        }
    }
}
