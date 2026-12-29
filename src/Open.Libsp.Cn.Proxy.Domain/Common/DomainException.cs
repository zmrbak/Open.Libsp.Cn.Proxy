namespace Open.Libsp.Cn.Proxy.Domain.Common;

/// <summary>
/// 领域规则异常。
/// <para>
/// 当业务概念本身的约束被违反时抛出，例如卡号为空、查询类型不在 1-5 范围内。
/// Api 层会把该异常统一映射为 HTTP 400。
/// </para>
/// </summary>
public sealed class DomainException : Exception
{
    /// <summary>
    /// 创建一个领域规则异常。
    /// </summary>
    /// <param name="message">面向调用方的业务错误说明。</param>
    public DomainException(string message) : base(message)
    {
    }
}
