namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

/// <summary>
/// 云图卡号格式规范化工具。
/// <para>
/// 规则：
/// <list type="number">
///   <item><description>去除首尾空白并转大写；</description></item>
///   <item><description>若为不超过 8 位的十六进制字符（0-9A-F），左侧补 0 到 8 位；</description></item>
///   <item><description>不满足条件时返回 null，调用方回退使用原值。</description></item>
/// </list>
/// 例如 <c>AAC68DE</c> → <c>0AAC68DE</c>。
/// </para>
/// </summary>
public static class CardMacNormalizer
{
    /// <summary>
    /// 尝试规范化卡号；无法规范化时返回 null。
    /// </summary>
    public static string? Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim().ToUpperInvariant();
        return trimmed.Length <= 8 && trimmed.All(Uri.IsHexDigit)
            ? trimmed.PadLeft(8, '0')
            : null;
    }
}
