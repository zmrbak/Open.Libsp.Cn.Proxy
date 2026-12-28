using System.Text.Json.Serialization;

namespace Open.Libsp.Cn.Proxy.Application.YunTu;

public sealed record YunTuResponse<T>(
    [property: JsonPropertyName("code")] int Code,
    [property: JsonPropertyName("msg")] string? Msg,
    [property: JsonPropertyName("data")] T? Data);
