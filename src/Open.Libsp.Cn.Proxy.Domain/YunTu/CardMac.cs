using Open.Libsp.Cn.Proxy.Domain.Common;

namespace Open.Libsp.Cn.Proxy.Domain.YunTu;

/// <summary>
/// 云图接口的卡号/读者证号参数（值对象）。
/// <para>
/// 只负责校验外部传入的原始值是否为空、是否超长；
/// 十六进制补零、转大写等格式规范化属于云图适配细节，放在
/// Infrastructure 层的 <c>CardMacNormalizer</c> 中处理。
/// </para>
/// </summary>
public sealed class CardMac : ValueObject
{
    private CardMac(string value)
    {
        Value = value;
    }

    /// <summary>去除首尾空白后的卡号值。</summary>
    public string Value { get; }

    /// <summary>
    /// 创建卡号值对象并校验非空与长度限制。
    /// </summary>
    /// <param name="value">请求传入的卡号。</param>
    /// <exception cref="DomainException">卡号为空或长度超过 64 时抛出。</exception>
    public static CardMac Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("参数 cardMac 不能为空。");
        }

        var normalized = value.Trim();
        if (normalized.Length > 64)
        {
            throw new DomainException("参数 cardMac 长度不能超过 64。");
        }

        return new CardMac(normalized);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
