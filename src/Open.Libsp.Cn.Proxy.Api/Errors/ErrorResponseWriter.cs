using Open.Libsp.Cn.Proxy.Application.Common;
using Open.Libsp.Cn.Proxy.Application.YunTu;

namespace Open.Libsp.Cn.Proxy.Api.Errors;

public static class ErrorResponseWriter
{
    public static async Task WriteAsync(HttpContext context, ErrorResponse error)
    {
        context.Response.StatusCode = error.StatusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        if (context.Request.Path.StartsWithSegments("/YunTu", StringComparison.OrdinalIgnoreCase))
        {
            await context.Response.WriteAsJsonAsync(new YunTuResponse<object?>(error.ErrorCode, error.Message, null));
        }
        else
        {
            await context.Response.WriteAsJsonAsync(new LibspResponse<object?>(false, error.ErrorCode, error.Message, null));
        }
    }
}
