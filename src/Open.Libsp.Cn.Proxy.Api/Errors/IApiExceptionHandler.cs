namespace Open.Libsp.Cn.Proxy.Api.Errors;

public interface IApiExceptionHandler
{
    bool CanHandle(Exception exception);

    ErrorResponse CreateResponse(Exception exception);
}
