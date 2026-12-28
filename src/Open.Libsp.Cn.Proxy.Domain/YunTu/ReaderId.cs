using Open.Libsp.Cn.Proxy.Domain.Common;

namespace Open.Libsp.Cn.Proxy.Domain.YunTu;

public sealed class ReaderId : ValueObject
{
    private ReaderId(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static ReaderId Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("参数 readerID 不能为空。");
        }

        var normalized = value.Trim();
        if (normalized.Length > 64)
        {
            throw new DomainException("参数 readerID 长度不能超过 64。");
        }

        return new ReaderId(normalized);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
