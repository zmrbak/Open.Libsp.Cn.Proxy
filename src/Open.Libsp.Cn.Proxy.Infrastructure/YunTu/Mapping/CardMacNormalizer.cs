namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

public static class CardMacNormalizer
{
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
