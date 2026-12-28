namespace Open.Libsp.Cn.Proxy.Application.Readers;

public sealed record ReaderInfoQueryResult(bool Success, int ErrorCode, string? Message, ReaderInfoDto? Data);
