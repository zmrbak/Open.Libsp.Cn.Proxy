using Open.Libsp.Cn.Proxy.Domain.Common;

namespace Open.Libsp.Cn.Proxy.Domain.Readers;

public sealed class ReaderQuery : ValueObject
{
    private static readonly HashSet<string> SupportedTypes = ["1", "2", "3", "4", "5"];

    private ReaderQuery(string type, string fieldValue, string? libCode, bool containAttr)
    {
        Type = type;
        FieldValue = fieldValue;
        LibCode = libCode;
        ContainAttr = containAttr;
    }

    public string Type { get; }

    public string FieldValue { get; }

    public string? LibCode { get; }

    public bool ContainAttr { get; }

    public static ReaderQuery Create(string? type, string? fieldValue, string? libCode, bool containAttr)
    {
        if (string.IsNullOrWhiteSpace(type) || !SupportedTypes.Contains(type.Trim()))
        {
            throw new DomainException("读者查询类型 type 必须为 1-5。");
        }

        if (string.IsNullOrWhiteSpace(fieldValue))
        {
            throw new DomainException("读者查询值 fieldValue 不能为空。");
        }

        return new ReaderQuery(
            type.Trim(),
            fieldValue.Trim(),
            string.IsNullOrWhiteSpace(libCode) ? null : libCode.Trim(),
            containAttr);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Type;
        yield return FieldValue;
        yield return LibCode;
        yield return ContainAttr;
    }
}
