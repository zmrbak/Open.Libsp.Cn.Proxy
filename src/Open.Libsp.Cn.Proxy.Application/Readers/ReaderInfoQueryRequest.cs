using System.Text.Json.Serialization;
using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Application.Readers;

/// <summary>
/// LSP 读者基础信息查询的请求模型（应用层 DTO）。
/// 字段名与 LSP 开放平台请求体保持一致。
/// </summary>
public sealed class ReaderInfoQueryRequest
{
    /// <summary>
    /// 读者查询类型：1 证号、2 账号、3 读者编号、4 身份证号、5 动态二维码。
    /// 使用 <see cref="FlexibleStringJsonConverter"/> 兼容数字写法。
    /// </summary>
    [JsonConverter(typeof(FlexibleStringJsonConverter))]
    public string? Type { get; set; }

    /// <summary>
    /// 读者查询值（与 <see cref="Type"/> 对应）。
    /// 使用 <see cref="FlexibleStringJsonConverter"/> 兼容数字写法，如 12645。
    /// </summary>
    [JsonConverter(typeof(FlexibleStringJsonConverter))]
    public string? FieldValue { get; set; }

    /// <summary>所属馆代码（可选）。</summary>
    public string? LibCode { get; set; }

    /// <summary>是否查询读者扩展属性。</summary>
    public bool ContainAttr { get; set; }
}
