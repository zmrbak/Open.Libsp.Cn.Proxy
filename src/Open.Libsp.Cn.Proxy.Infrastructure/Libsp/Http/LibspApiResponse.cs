namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Http;

public sealed record LibspApiResponse<T>(bool Success, int ErrorCode, string? Message, T? Data);
