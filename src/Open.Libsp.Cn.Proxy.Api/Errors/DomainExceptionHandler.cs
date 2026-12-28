using Open.Libsp.Cn.Proxy.Domain.Common;

namespace Open.Libsp.Cn.Proxy.Api.Errors;

public sealed class DomainExceptionHandler : IApiExceptionHandler
{
    public bool CanHandle(Exception exception) => exception is DomainException;

    public ErrorResponse CreateResponse(Exception exception)
    {
        var domainException = (DomainException)exception;
        return new ErrorResponse(StatusCodes.Status400BadRequest, StatusCodes.Status400BadRequest, domainException.Message);
    }
}
