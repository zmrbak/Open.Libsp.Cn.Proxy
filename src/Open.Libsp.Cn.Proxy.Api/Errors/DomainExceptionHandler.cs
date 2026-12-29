using Open.Libsp.Cn.Proxy.Domain.Common;

namespace Open.Libsp.Cn.Proxy.Api.Errors;

/// <summary>
/// 领域规则异常处理器：领域约束违反属于调用方参数问题，返回 HTTP 400。
/// </summary>
public sealed class DomainExceptionHandler : IApiExceptionHandler
{
    public bool CanHandle(Exception exception) => exception is DomainException;

    public ErrorResponse CreateResponse(Exception exception)
    {
        var domainException = (DomainException)exception;
        return new ErrorResponse(StatusCodes.Status400BadRequest, StatusCodes.Status400BadRequest, domainException.Message);
    }
}
