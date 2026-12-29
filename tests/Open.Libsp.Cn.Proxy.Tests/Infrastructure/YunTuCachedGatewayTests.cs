using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Caching;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Infrastructure;

/// <summary>
/// 缓存装饰器 <see cref="CachedYunTuReaderInfoGateway"/> 测试：
/// 覆盖缓存命中、useCache=false 语义、并发合并、失败不缓存等行为。
/// </summary>
public class YunTuCachedGatewayTests
{
    [Fact]
    public async Task GetCardInfoAsync_CachesSuccessfulResponse_AndNormalizesCacheKey()
    {
        // 不同写法的等价卡号（AAC68DE 与 0AAC68DE）应共享同一个规范化缓存 key，只查一次后端。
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
        // useCache=false：每次都跳过读取并直接查后端，但每次都刷新缓存；
        // 之后的默认请求会命中最后一次写入的缓存，不再查后端。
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
        // 默认请求第一次查后端并写缓存，第二次直接命中缓存。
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
        // 模拟并发缓存未命中：第一个请求阻塞在后端查询中，第二个请求应复用在途任务，
        // 最终后端只被调用一次，两个调用方拿到同一响应实例。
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
        // data 为 null 的“未查询到”响应不缓存：连续两次默认请求都会查后端。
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

    /// <summary>
    /// 内层网关替身：统计调用次数，可选通过 gate 人为阻塞以模拟并发。
    /// </summary>
    private sealed class FakeInnerGateway : IYunTuGateway
    {
        private readonly YunTuResponse<YunTuReaderDto> _response;
        private readonly TaskCompletionSource<bool>? _gate;

        public FakeInnerGateway(YunTuResponse<YunTuReaderDto> response, TaskCompletionSource<bool>? gate = null)
        {
            _response = response;
            _gate = gate;
        }

        /// <summary>第一次进入后端查询时触发，便于测试同步控制并发时序。</summary>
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

    /// <summary>内存字典缓存替身，用于验证 Set 次数与内容。</summary>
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
