namespace Open.Libsp.Cn.Proxy.Domain.Common;

/// <summary>
/// 领域值对象基类。
/// <para>
/// 值对象没有独立身份标识，相等性由所有组成字段共同决定。
/// 例如 <c>CardMac("AAC68DE")</c> 与另一个相同值的卡号对象应视为相等。
/// 子类只需实现 <see cref="GetEqualityComponents"/> 返回参与比较的字段。
/// </para>
/// </summary>
public abstract class ValueObject
{
    /// <summary>
    /// 返回参与相等性比较与哈希计算的所有字段。
    /// 实现方必须保证返回顺序稳定，且只返回用于定义对象值的字段。
    /// </summary>
    protected abstract IEnumerable<object?> GetEqualityComponents();

    /// <summary>
    /// 按类型与全部组成字段比较两个值对象是否相等。
    /// </summary>
    public override bool Equals(object? obj)
        => obj is not null
           && obj.GetType() == GetType()
           && GetEqualityComponents().SequenceEqual(((ValueObject)obj).GetEqualityComponents());

    /// <summary>
    /// 对所有组成字段依次计算哈希，保证两个相等的值对象具有相同哈希码。
    /// </summary>
    public override int GetHashCode()
        => GetEqualityComponents().Aggregate(0, (hash, component) => HashCode.Combine(hash, component));
}
