using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;

namespace Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;

/// <summary>
/// 构造云图统一响应 <c>{ code, msg, data }</c> 的工具。
/// <para>
/// 业务规则：
/// <list type="bullet">
///   <item><description>data.Status 为 0（正常）或 2（停用）→ code=0、msg="正常"；</description></item>
///   <item><description>其他状态 → code=1、msg=对应 reason（为空时“其他错误”），data 仍保留；</description></item>
///   <item><description>未查询到数据 → code=1、msg="未查询到读者信息"、data=null；</description></item>
///   <item><description>上游失败 → code 为上游错误码（为 0 时兜底 1），data=null。</description></item>
/// </list>
/// </para>
/// </summary>
public static class YunTuResponseFactory
{
    /// <summary>
    /// 用已映射的云图读者数据构造成功/业务非正常响应。
    /// </summary>
    public static YunTuResponse<YunTuReaderDto> Success(YunTuReaderDto data)
    {
        // 云图状态 0（正常）或 2（停用）时外层业务码返回 0，其余状态统一返回 1。
        if (data.Status is 0 or 2)
        {
            return new YunTuResponse<YunTuReaderDto>(0, "正常", data);
        }

        // 其他状态仍返回 data，外层 code=1，msg 使用状态说明。
        var msg = string.IsNullOrWhiteSpace(data.Reason) ? "其他错误" : data.Reason;
        return new YunTuResponse<YunTuReaderDto>(1, msg, data);
    }

    /// <summary>
    /// LSP 调用成功但未返回读者数据时使用的“未查询到”响应。
    /// </summary>
    public static YunTuResponse<YunTuReaderDto> NotFound()
        => new(1, "未查询到读者信息", null);

    /// <summary>
    /// 将 LSP 业务失败结果转换为云图失败响应。
    /// </summary>
    public static YunTuResponse<YunTuReaderDto> FromFailure(ReaderInfoQueryResult result)
    {
        var code = result.ErrorCode == 0 ? 1 : result.ErrorCode;
        return new YunTuResponse<YunTuReaderDto>(code, result.Message ?? "查询失败", null);
    }
}
