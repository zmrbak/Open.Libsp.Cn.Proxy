namespace Open.Libsp.Cn.Proxy.Application.Common;

public sealed record LibspResponse<T>(bool Success, int ErrCode, string? Message, T? Data);
