using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Open.Libsp.Cn.Proxy.Application.Common;

/// <summary>
/// 兼容 JSON 字符串字段被传成数字或布尔值的转换器。
/// <para>
/// 例如调用方把 <c>type</c> 写成数字 <c>3</c>、把 <c>fieldValue</c> 写成数字 <c>12645</c>，
/// 默认的 <see cref="string"/> 反序列化会失败；使用本转换器后统一转成字符串。
/// 写入时仍按字符串输出，保证响应/请求格式稳定。
/// </para>
/// </summary>
public sealed class FlexibleStringJsonConverter : JsonConverter<string?>
{
    /// <summary>
    /// 读取 JSON token 并转换成字符串。
    /// 数字使用 InvariantCulture，避免不同区域设置导致小数点/千分位差异。
    /// </summary>
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number => reader.TryGetInt64(out var longValue)
                ? longValue.ToString(CultureInfo.InvariantCulture)
                : reader.GetDecimal().ToString(CultureInfo.InvariantCulture),
            JsonTokenType.True => bool.TrueString,
            JsonTokenType.False => bool.FalseString,
            JsonTokenType.Null => null,
            _ => throw new JsonException($"无法将 JSON 类型 {reader.TokenType} 转换为字符串。"),
        };
    }

    /// <summary>
    /// 将字符串写回 JSON；null 写成 JSON null。
    /// </summary>
    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
        }
        else
        {
            writer.WriteStringValue(value);
        }
    }
}
