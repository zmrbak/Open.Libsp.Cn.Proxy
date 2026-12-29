using FluentValidation;

namespace Open.Libsp.Cn.Proxy.Api.Errors;

/// <summary>
/// FluentValidation 校验异常处理器：将多条校验错误合并为一条消息，返回 HTTP 400。
/// </summary>
public sealed class ValidationExceptionHandler : IApiExceptionHandler
{
    public bool CanHandle(Exception exception) => exception is ValidationException;

    public ErrorResponse CreateResponse(Exception exception)
    {
        var validationException = (ValidationException)exception;
        // 去重后用中文分号拼接，保持与其它错误响应一致的 msg/message 单字符串格式。
        var message = string.Join("；", validationException.Errors.Select(error => error.ErrorMessage).Distinct());
        return new ErrorResponse(StatusCodes.Status400BadRequest, StatusCodes.Status400BadRequest, message);
    }
}
