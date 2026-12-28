namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;

public sealed record LibspToken(string AccessToken, DateTimeOffset ExpiresAtUtc);
