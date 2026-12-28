namespace Open.Libsp.Cn.Proxy.Application.Readers;

public sealed class ReaderInfoDto
{
    public long? UserId { get; set; }

    public string? AccountId { get; set; }

    public string? Name { get; set; }

    public string? CardId { get; set; }

    public string? UserBarcode { get; set; }

    public string? PatronStatus { get; set; }

    public decimal? Deposit { get; set; }

    public decimal? Prepayment { get; set; }

    public decimal? ServiceCharge { get; set; }

    public string? PicUrl { get; set; }

    public string? Gender { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? BirthDate { get; set; }

    public string? Status { get; set; }

    public string? RegDate { get; set; }

    public string? ExpirationDate { get; set; }

    public long? UserGroupId { get; set; }

    public string? UserGroupCode { get; set; }

    public string? UserGroupName { get; set; }

    public string? Rule { get; set; }

    public int? BookNum { get; set; }

    public int? LimitDays { get; set; }

    public ReaderAttributesDto? UserAttrs { get; set; }

    public List<ReaderAddressDto>? UserAddresses { get; set; }
}
