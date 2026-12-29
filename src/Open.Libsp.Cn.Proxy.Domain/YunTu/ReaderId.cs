using Open.Libsp.Cn.Proxy.Domain.Common;

namespace Open.Libsp.Cn.Proxy.Domain.YunTu;

/// <summary>
/// 云图接口的读者编号参数（值对象）。
/// <para>
/// 对应云图查询接口的 <c>readerID</c> 查询参数，校验非空且长度不超过 64。
/// 注意：响应中的 <c>readerID</c> 字段当前只取 LSP 返回的 <c>accountId</c>，
/// 与本查询参数是两回事。
/// </para>
/// </summary>
public sealed class ReaderId : ValueObject
{
    private ReaderId(string value)
    {
        Value = value;
    }

    /// <summary>去除首尾空白后的读者编号。</summary>
    public string Value { get; }

    /// <summary>
    /// 创建读者编号值对象并校验非空与长度限制。
    /// </summary>
    /// <param name="value">请求传入的读者编号。</param>
    /// <exception cref="DomainException">读者编号为空或长度超过 64 时抛出。</exception>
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
