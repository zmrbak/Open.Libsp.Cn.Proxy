using System.Net;
using System.Text;

namespace Open.Libsp.Cn.Proxy.Tests.Infrastructure;

/// <summary>
/// 测试用 <see cref="HttpMessageHandler"/> 桩。
/// <para>
/// 截获 <see cref="HttpClient"/> 发出的请求，把方法、URL、请求头（含 Content 头）与请求体
/// 记录到 <see cref="Requests"/>，再交给测试提供的 responder 返回模拟响应。
/// </para>
/// </summary>
internal sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<CapturedRequest, HttpResponseMessage> _responder;

    public StubHttpMessageHandler(Func<CapturedRequest, HttpResponseMessage> responder)
    {
        _responder = responder;
    }

    /// <summary>按调用顺序记录所有发起的请求。</summary>
    public List<CapturedRequest> Requests { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        // 合并请求头与内容头，统一用大小写不敏感的字典保存，便于断言 Authorization/Content-Type 等。
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in request.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        var body = string.Empty;
        if (request.Content is not null)
        {
            foreach (var header in request.Content.Headers)
            {
                headers[header.Key] = string.Join(",", header.Value);
            }

            body = await request.Content.ReadAsStringAsync(cancellationToken);
        }

        var captured = new CapturedRequest(
            request.Method.Method,
            request.RequestUri?.ToString() ?? string.Empty,
            headers,
            body);

        Requests.Add(captured);
        return _responder(captured);
    }

    /// <summary>快捷构造 JSON 响应消息（默认 HTTP 200）。</summary>
    public static HttpResponseMessage Json(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
        => new(statusCode) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
}

/// <summary>被捕获的 HTTP 请求快照。</summary>
internal sealed record CapturedRequest(
    string Method,
    string Uri,
    IReadOnlyDictionary<string, string> Headers,
    string Body);
