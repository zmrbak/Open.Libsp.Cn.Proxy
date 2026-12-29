using System.Globalization;
using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.YunTu;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

/// <summary>
/// LSP 读者信息到云图读者信息的字段映射器。
/// <para>
/// 映射约定：
/// <list type="bullet">
///   <item><description>status 先按 LSP <c>patronStatus</c> 映射为云图协议状态码；若 <c>expirationDate</c> 已过期，则覆盖为“失效(5)”；</description></item>
///   <item><description>reason 使用超星状态描述并附带原始 patronStatus（过期时为“失效(...)”，不读 <c>status</c>）；</description></item>
///   <item><description>readerID 只取 LSP <c>accountId</c>；</description></item>
///   <item><description>cardMac 优先取 <c>userBarcode</c> 规范化结果，失败时回退请求卡号；</description></item>
///   <item><description>gender：0→男、1→女、空→null、其他原样；</description></item>
///   <item><description>department 按 <c>collegeDept → department → unit</c> 回退。</description></item>
/// </list>
/// </para>
/// </summary>
public static class YunTuReaderMapper
{
    /// <summary>
    /// 将 LSP 读者数据映射为云图 DTO。
    /// </summary>
    /// <param name="reader">LSP 返回的读者数据。</param>
    /// <param name="fallbackCardMac">LSP 条码号无法规范化时使用的外部请求卡号（可选）。</param>
    public static YunTuReaderDto Map(
        ReaderInfoDto reader,
        string? fallbackCardMac = null)
    {
        var (status, reason) = MapStatus(reader);

        return new YunTuReaderDto
        {
            Status = status,
            Reason = reason,
            // 云图 readerID 仅取 LSP accountId；空白则返回 null。
            ReaderID = string.IsNullOrWhiteSpace(reader.AccountId) ? null : reader.AccountId.Trim(),
            // 优先使用 LSP userBarcode 规范化卡号，其次回退请求卡号（同样要求可规范化）。
            CardMac = CardMacNormalizer.Normalize(reader.UserBarcode)
                ?? CardMacNormalizer.Normalize(fallbackCardMac),
            UserName = reader.Name,
            Gender = MapGender(reader.Gender),
            UserClass = reader.UserGroupName,
            Department = reader.UserAttrs?.CollegeDept
                ?? reader.UserAttrs?.Department
                ?? reader.UserAttrs?.Unit,
        };
    }

    /// <summary>
    /// 根据 LSP patronStatus 映射云图协议状态码与超星描述。
    /// <para>
    /// 返回示例：patronStatus "3"（超星“冻结”）→ status = 2（云图“停用”），
    /// reason = "冻结(3)"（超星描述 + 原始 patronStatus）。
    /// </para>
    /// </summary>
    private static (int Status, string Reason) MapStatus(ReaderInfoDto reader)
    {
        var patronStatus = reader.PatronStatus?.Trim();

        // status 使用云图状态码；description 使用超星侧的状态描述。
        var (status, description) = patronStatus switch
        {
            "0" => (UserStatus.注销, "注销"),
            "1" => (UserStatus.正常, "正常"),
            "2" => (UserStatus.挂失, "挂失"),
            "3" => (UserStatus.停用, "冻结"),
            _ => (UserStatus.其他错误, "其他错误"),
        };

        // expirationDate 已过期时优先判定为云图“失效”，覆盖 patronStatus 映射结果。
        if (IsExpired(reader.ExpirationDate))
        {
            status = UserStatus.失效;
            description = "失效";
        }

        // 描述保留超星状态名称，并附带原始 patronStatus 便于排查与对接核对。
        var patronStatusText = string.IsNullOrWhiteSpace(patronStatus) ? "未提供" : patronStatus;
        return ((int)status, $"{description}({patronStatusText})");
    }

    /// <summary>
    /// 判断 LSP 的 expirationDate 是否已过期。
    /// 空值或无法解析时视为未过期，不覆盖 patronStatus 映射。
    /// </summary>
    private static bool IsExpired(string? expirationDate)
    {
        if (string.IsNullOrWhiteSpace(expirationDate))
        {
            return false;
        }

        return DateTimeOffset.TryParse(
            expirationDate.Trim(),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeLocal,
            out var expiration)
            && expiration < DateTimeOffset.Now;
    }

    /// <summary>
    /// 性别值转换：LSP 约定 0=男、1=女；其他非空值原样返回。
    /// </summary>
    private static string? MapGender(string? gender)
    {
        var value = gender?.Trim();
        return value switch
        {
            "0" => "男",
            "1" => "女",
            null or "" => null,
            _ => value,
        };
    }
}
