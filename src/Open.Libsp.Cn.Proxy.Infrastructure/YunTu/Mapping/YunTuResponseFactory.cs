using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

public static class YunTuResponseFactory
{
    public static YunTuResponse<YunTuReaderDto> Success(YunTuReaderDto data)
    {
        if (data.Status == 0)
        {
            return new YunTuResponse<YunTuReaderDto>(0, "正常", data);
        }

        var msg = string.IsNullOrWhiteSpace(data.Reason) ? "其他错误" : data.Reason;
        return new YunTuResponse<YunTuReaderDto>(1, msg, data);
    }

    public static YunTuResponse<YunTuReaderDto> NotFound()
        => new(1, "未查询到读者信息", null);

    public static YunTuResponse<YunTuReaderDto> FromFailure(ReaderInfoQueryResult result)
    {
        var code = result.ErrorCode == 0 ? 1 : result.ErrorCode;
        return new YunTuResponse<YunTuReaderDto>(code, result.Message ?? "查询失败", null);
    }
}
