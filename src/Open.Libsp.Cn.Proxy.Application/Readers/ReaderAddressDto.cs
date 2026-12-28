namespace Open.Libsp.Cn.Proxy.Application.Readers;

public sealed class ReaderAddressDto
{
    public long? AddressId { get; set; }

    public long? UserId { get; set; }

    public string? AddressType { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Province { get; set; }

    public string? CountryCode { get; set; }

    public string? Postcode { get; set; }

    public string? Remark { get; set; }

    public string? DefaultFlag { get; set; }
}
