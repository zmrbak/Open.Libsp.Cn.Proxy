using FluentValidation;

namespace Open.Libsp.Cn.Proxy.Api.Errors;

public sealed class ValidationExceptionHandler : IApiExceptionHandler
{
    public bool CanHandle(Exception exception) => exception is ValidationException;

    public ErrorResponse CreateResponse(Exception exception)
    {
        var validationException = (ValidationException)exception;
        var message = string.Join("；", validationException.Errors.Select(error => error.ErrorMessage).Distinct());
        return new ErrorResponse(StatusCodes.Status400BadRequest, StatusCodes.Status400BadRequest, message);
    }
}
