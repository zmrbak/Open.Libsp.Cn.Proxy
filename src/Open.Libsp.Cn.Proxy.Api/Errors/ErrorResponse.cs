namespace Open.Libsp.Cn.Proxy.Api.Errors;

public sealed record ErrorResponse(int StatusCode, int ErrorCode, string Message);
