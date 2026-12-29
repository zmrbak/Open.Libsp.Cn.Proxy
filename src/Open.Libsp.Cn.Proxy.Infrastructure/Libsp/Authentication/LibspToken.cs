namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;

/// <summary>
/// LSP OAuth access_token 及其过期时间。
/// </summary>
/// <param name="AccessToken">访问令牌。</param>
/// <param name="ExpiresAtUtc">令牌过期时间（UTC）。</param>
public sealed record LibspToken(string AccessToken, DateTimeOffset ExpiresAtUtc);
