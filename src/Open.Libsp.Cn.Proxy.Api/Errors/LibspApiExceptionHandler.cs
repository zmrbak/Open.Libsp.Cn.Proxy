using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Api.Errors;

public sealed class LibspApiExceptionHandler : IApiExceptionHandler
{
    public bool CanHandle(Exception exception) => exception is LibspApiException;

    public ErrorResponse CreateResponse(Exception exception)
    {
        var apiException = (LibspApiException)exception;
        var statusCode = apiException.ErrorCode == StatusCodes.Status500InternalServerError
            ? StatusCodes.Status500InternalServerError
            : StatusCodes.Status502BadGateway;
        return new ErrorResponse(statusCode, apiException.ErrorCode ?? StatusCodes.Status502BadGateway, apiException.Message);
    }
}
