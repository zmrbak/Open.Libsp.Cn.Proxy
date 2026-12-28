using Open.Libsp.Cn.Proxy.Domain.Readers;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

public static class YunTuReaderQueryFactory
{
    // LSP 读者查询类型：1 证号（读者条码号/cardMac），2 账号（读者编号 accountId）。
    public const string CardInfoQueryType = "1";

    public const string ReaderInfoQueryType = "2";

    private const bool ContainAttr = true;

    public static ReaderQuery CreateCardInfoQuery(string cardMac)
        => ReaderQuery.Create(CardInfoQueryType, CardMacNormalizer.Normalize(cardMac) ?? cardMac, null, ContainAttr);

    public static ReaderQuery CreateReaderInfoQuery(string readerId)
        => ReaderQuery.Create(ReaderInfoQueryType, readerId, null, ContainAttr);
}
