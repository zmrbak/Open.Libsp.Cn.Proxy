using System.Text.Json.Serialization;

namespace Open.Libsp.Cn.Proxy.Application.YunTu;

public sealed class YunTuReaderDto
{
    [JsonPropertyName("status")]
    public int? Status { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    [JsonPropertyName("readerID")]
    public string? ReaderID { get; set; }

    [JsonPropertyName("cardMac")]
    public string? CardMac { get; set; }

    [JsonPropertyName("userName")]
    public string? UserName { get; set; }

    [JsonPropertyName("gender")]
    public string? Gender { get; set; }

    [JsonPropertyName("userClass")]
    public string? UserClass { get; set; }

    [JsonPropertyName("department")]
    public string? Department { get; set; }
}
