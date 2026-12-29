using Open.Libsp.Cn.Proxy.Domain.Readers;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

/// <summary>
/// 将云图查询转换为 LSP <see cref="ReaderQuery"/> 的工厂。
/// </summary>
public static class YunTuReaderQueryFactory
{
    /// <summary>LSP 查询类型 1：证号（读者条码号/cardMac）。</summary>
    public const string CardInfoQueryType = "1";

    /// <summary>LSP 查询类型 2：账号（读者编号 accountId）。</summary>
    public const string ReaderInfoQueryType = "2";

    /// <summary>云图转换需要院系/部门等扩展属性，因此固定查询扩展属性。</summary>
    private const bool ContainAttr = true;

    /// <summary>
    /// 构造按卡号查询的 LSP 条件。
    /// 卡号优先使用规范化结果；无法规范化时使用原值，libCode 传 null。
    /// </summary>
    public static ReaderQuery CreateCardInfoQuery(string cardMac)
        => ReaderQuery.Create(CardInfoQueryType, CardMacNormalizer.Normalize(cardMac) ?? cardMac, null, ContainAttr);

    /// <summary>
    /// 构造按读者编号/账号查询的 LSP 条件。
    /// </summary>
    public static ReaderQuery CreateReaderInfoQuery(string readerId)
        => ReaderQuery.Create(ReaderInfoQueryType, readerId, null, ContainAttr);
}
