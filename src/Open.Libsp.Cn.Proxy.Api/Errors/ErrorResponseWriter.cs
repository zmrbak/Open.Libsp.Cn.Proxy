using Open.Libsp.Cn.Proxy.Application.Common;
using Open.Libsp.Cn.Proxy.Application.YunTu;

namespace Open.Libsp.Cn.Proxy.Api.Errors;

/// <summary>
/// 将 <see cref="ErrorResponse"/> 写入 HTTP 响应。
/// <para>
/// 根据请求路径选择错误响应格式：
/// <list type="bullet">
///   <item><description><c>/YunTu</c> 前缀：云图格式 <c>{ code, msg, data:null }</c>；</description></item>
///   <item><description>其他路径：LSP 格式 <c>{ success:false, errCode, message, data:null }</c>。</description></item>
/// </list>
/// </para>
/// </summary>
public static class ErrorResponseWriter
{
    /// <summary>
    /// 写入错误响应并设置对应 HTTP 状态码。
    /// </summary>
    public static async Task WriteAsync(HttpContext context, ErrorResponse error)
    {
        context.Response.StatusCode = error.StatusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        if (context.Request.Path.StartsWithSegments("/YunTu", StringComparison.OrdinalIgnoreCase))
        {
            // 云图调用方只认识 code/msg/data。
            await context.Response.WriteAsJsonAsync(new YunTuResponse<object?>(error.ErrorCode, error.Message, null));
        }
        else
        {
            // 非云图路径按 LSP 风格返回。
            await context.Response.WriteAsJsonAsync(new LibspResponse<object?>(false, error.ErrorCode, error.Message, null));
        }
    }
}
