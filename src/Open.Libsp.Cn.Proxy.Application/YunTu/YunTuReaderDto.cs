using System.Text.Json.Serialization;

namespace Open.Libsp.Cn.Proxy.Application.YunTu;

/// <summary>
/// 云图接口返回的读者信息模型。
/// <para>
/// 字段名称通过 <see cref="JsonPropertyNameAttribute"/> 固定为云图协议要求的
/// camelCase 风格（readerID、cardMac、userName 等）。
/// </para>
/// </summary>
public sealed class YunTuReaderDto
{
    /// <summary>读者状态码，取值见领域枚举 <c>UserStatus</c>（0/1/3/4/8）。</summary>
    [JsonPropertyName("status")]
    public int? Status { get; set; }

    /// <summary>读者状态说明，与 <see cref="Status"/> 对应。</summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    /// <summary>读者编号；仅来自 LSP 的 accountId。</summary>
    [JsonPropertyName("readerID")]
    public string? ReaderID { get; set; }

    /// <summary>卡号；来自 LSP userBarcode 规范化结果，或回退为请求卡号。</summary>
    [JsonPropertyName("cardMac")]
    public string? CardMac { get; set; }

    /// <summary>读者姓名。</summary>
    [JsonPropertyName("userName")]
    public string? UserName { get; set; }

    /// <summary>性别（男/女/原值/null）。</summary>
    [JsonPropertyName("gender")]
    public string? Gender { get; set; }

    /// <summary>读者类别。</summary>
    [JsonPropertyName("userClass")]
    public string? UserClass { get; set; }

    /// <summary>院系/部门。</summary>
    [JsonPropertyName("department")]
    public string? Department { get; set; }
}
