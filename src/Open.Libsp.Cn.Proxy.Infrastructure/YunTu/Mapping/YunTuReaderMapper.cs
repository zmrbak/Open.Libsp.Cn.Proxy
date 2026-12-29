using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.YunTu;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

/// <summary>
/// LSP 读者信息到云图读者信息的字段映射器。
/// <para>
/// 映射约定：
/// <list type="bullet">
///   <item><description>status/reason 只来自 LSP <c>patronStatus</c>，不读 <c>status</c>，也不按有效期改写；</description></item>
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
    /// 根据 LSP patronStatus 映射云图状态码与状态说明。
    /// </summary>
    private static (int Status, string Reason) MapStatus(ReaderInfoDto reader)
    {
        var statusCode = reader.PatronStatus?.Trim();

        var status = statusCode switch
        {
            "0" => UserStatus.注销,
            "1" => UserStatus.正常,
            "2" => UserStatus.挂失,
            "3" => UserStatus.过期,
            _ => UserStatus.其他错误,
        };

        // 返回显式协议数值与枚举名称字符串（如 0 / "正常"）。
        return ((int)status, status.ToString());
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
