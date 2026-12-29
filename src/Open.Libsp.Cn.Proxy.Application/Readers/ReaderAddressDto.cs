namespace Open.Libsp.Cn.Proxy.Application.Readers;

/// <summary>
/// LSP 读者地址信息（<c>userAddresses</c> 列表项）。
/// </summary>
public sealed class ReaderAddressDto
{
    /// <summary>地址 ID。</summary>
    public long? AddressId { get; set; }

    /// <summary>所属用户 ID。</summary>
    public long? UserId { get; set; }

    /// <summary>地址类型。</summary>
    public string? AddressType { get; set; }

    /// <summary>详细地址。</summary>
    public string? Address { get; set; }

    /// <summary>城市。</summary>
    public string? City { get; set; }

    /// <summary>省份。</summary>
    public string? Province { get; set; }

    /// <summary>国家/地区代码。</summary>
    public string? CountryCode { get; set; }

    /// <summary>邮政编码。</summary>
    public string? Postcode { get; set; }

    /// <summary>备注。</summary>
    public string? Remark { get; set; }

    /// <summary>是否默认地址标记。</summary>
    public string? DefaultFlag { get; set; }
}
