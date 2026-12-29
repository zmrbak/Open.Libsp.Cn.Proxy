namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;

/// <summary>
/// 线程安全的 LSP access_token 内存存储。
/// <para>
/// 以绝对过期时间判断令牌是否可用，并预留 30 秒安全提前量，
/// 避免在令牌即将失效时发出请求导致 401。
/// </para>
/// </summary>
public sealed class LibspTokenStore
{
    /// <summary>提前视为过期的安全时间窗口。</summary>
    private static readonly TimeSpan ExpirySafetyMargin = TimeSpan.FromSeconds(30);

    private readonly object _sync = new();
    private string? _accessToken;
    private DateTimeOffset _expiresAtUtc;

    /// <summary>
    /// 尝试获取仍在有效期内的令牌。
    /// </summary>
    /// <param name="accessToken">有效时输出 token，否则输出空字符串。</param>
    /// <returns>存在可用 token 时返回 true。</returns>
    public bool TryGetValidToken(out string accessToken)
    {
        lock (_sync)
        {
            if (!string.IsNullOrWhiteSpace(_accessToken) && _expiresAtUtc > DateTimeOffset.UtcNow.Add(ExpirySafetyMargin))
            {
                accessToken = _accessToken;
                return true;
            }

            accessToken = string.Empty;
            return false;
        }
    }

    /// <summary>
    /// 保存新获取的令牌。
    /// </summary>
    public void Store(LibspToken token)
    {
        lock (_sync)
        {
            _accessToken = token.AccessToken;
            _expiresAtUtc = token.ExpiresAtUtc;
        }
    }

    /// <summary>
    /// 清除缓存令牌（收到上游 401 时使用）。
    /// </summary>
    public void Clear()
    {
        lock (_sync)
        {
            _accessToken = null;
            _expiresAtUtc = DateTimeOffset.MinValue;
        }
    }
}
