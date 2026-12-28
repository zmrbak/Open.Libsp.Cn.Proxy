using System.Text.Json.Serialization;
using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Application.Readers;

public sealed class ReaderInfoQueryRequest
{
    /// <summary>读者查询类型：1 证号 2 账号 3 读者编号 4 身份证号 5 动态二维码。</summary>
    [JsonConverter(typeof(FlexibleStringJsonConverter))]
    public string? Type { get; set; }

    /// <summary>读者查询值。</summary>
    [JsonConverter(typeof(FlexibleStringJsonConverter))]
    public string? FieldValue { get; set; }

    /// <summary>所属馆代码（可选）。</summary>
    public string? LibCode { get; set; }

    /// <summary>是否查询读者属性。</summary>
    public bool ContainAttr { get; set; }
}
