using Open.Libsp.Cn.Proxy.Domain.Common;

namespace Open.Libsp.Cn.Proxy.Domain.Readers;

/// <summary>
/// LSP 读者基础信息查询条件（值对象）。
/// <para>
/// 对应 LSP 开放平台 <c>/open/fu/userinfo/basicinfo/</c> 的请求参数：
/// <list type="bullet">
///   <item><description><see cref="Type"/>：查询类型 1 证号、2 账号、3 读者编号、4 身份证号、5 动态二维码；</description></item>
///   <item><description><see cref="FieldValue"/>：与查询类型对应的查询值；</description></item>
///   <item><description><see cref="LibCode"/>：所属馆代码，可为空；</description></item>
///   <item><description><see cref="ContainAttr"/>：是否返回扩展属性。</description></item>
/// </list>
/// </para>
/// </summary>
public sealed class ReaderQuery : ValueObject
{
    /// <summary>
    /// LSP 当前支持的查询类型集合。
    /// </summary>
    private static readonly HashSet<string> SupportedTypes = ["1", "2", "3", "4", "5"];

    /// <summary>
    /// 私有构造函数：强制调用方通过 <see cref="Create"/> 创建，确保对象始终满足业务约束。
    /// </summary>
    private ReaderQuery(string type, string fieldValue, string? libCode, bool containAttr)
    {
        Type = type;
        FieldValue = fieldValue;
        LibCode = libCode;
        ContainAttr = containAttr;
    }

    /// <summary>查询类型（1-5）。</summary>
    public string Type { get; }

    /// <summary>查询值（已去除首尾空白）。</summary>
    public string FieldValue { get; }

    /// <summary>所属馆代码（空字符串会被规范化为 null）。</summary>
    public string? LibCode { get; }

    /// <summary>是否查询读者扩展属性。</summary>
    public bool ContainAttr { get; }

    /// <summary>
    /// 创建并校验读者查询条件。
    /// </summary>
    /// <param name="type">查询类型，必须为 1-5。</param>
    /// <param name="fieldValue">查询值，不能为空。</param>
    /// <param name="libCode">所属馆代码，可为空。</param>
    /// <param name="containAttr">是否查询扩展属性。</param>
    /// <exception cref="DomainException">类型不合法或查询值为空时抛出。</exception>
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

    /// <summary>
    /// 值对象的相等性由全部四个字段共同决定。
    /// </summary>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Type;
        yield return FieldValue;
        yield return LibCode;
        yield return ContainAttr;
    }
}
