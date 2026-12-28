using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.YunTu;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

public static class YunTuReaderMapper
{
    public static YunTuReaderDto Map(
        ReaderInfoDto reader,
        string? fallbackCardMac = null)
    {
        var (status, reason) = MapStatus(reader);

        return new YunTuReaderDto
        {
            Status = status,
            Reason = reason,
            ReaderID = string.IsNullOrWhiteSpace(reader.AccountId) ? null : reader.AccountId.Trim(),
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

        return ((int)status, status.ToString());
    }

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
