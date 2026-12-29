using System.Text.Json.Serialization;

namespace Open.Libsp.Cn.Proxy.Application.YunTu;

/// <summary>
/// 云图接口统一响应包装。
/// <para>
/// JSON 输出形状固定为：
/// <c>{ "code": 0, "msg": "正常", "data": { ... } }</c>。
/// 云图调用方根据 <c>code</c> 判断业务成败，HTTP 状态码 200 不代表业务一定成功。
/// </para>
/// </summary>
/// <typeparam name="T">业务数据类型。</typeparam>
/// <param name="Code">业务码：0 正常；非 0 表示业务失败/异常。</param>
/// <param name="Msg">业务提示信息。</param>
/// <param name="Data">业务数据；未查询或失败时通常为 null。</param>
public sealed record YunTuResponse<T>(
    [property: JsonPropertyName("code")] int Code,
    [property: JsonPropertyName("msg")] string? Msg,
    [property: JsonPropertyName("data")] T? Data);
