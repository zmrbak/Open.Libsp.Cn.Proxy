namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;

/// <summary>
/// 提供有效 LSP access_token 的组件。
/// <para>
/// 先读 <see cref="LibspTokenStore"/> 缓存；缓存失效时通过信号量串行刷新，
/// 避免高并发下同时请求 OAuth 接口。401 场景由 <c>LibspApiClient</c> 调用
/// <see cref="Invalidate"/> 清除缓存后重试。
/// </para>
/// </summary>
public sealed class LibspTokenProvider
{
    private readonly LibspOAuthClient _oauthClient;
    private readonly LibspTokenStore _tokenStore;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    public LibspTokenProvider(LibspOAuthClient oauthClient, LibspTokenStore tokenStore)
    {
        _oauthClient = oauthClient;
        _tokenStore = tokenStore;
    }

    /// <summary>
    /// 获取有效的 access_token；如缓存不可用则向 LSP 重新申请。
    /// </summary>
    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        // 无锁快路径：大多数请求直接命中有效 token，不进入信号量排队。
        if (_tokenStore.TryGetValidToken(out var accessToken))
        {
            return accessToken;
        }

        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
            // 双重检查：可能在等待锁期间已有其他请求完成刷新。
            if (_tokenStore.TryGetValidToken(out accessToken))
            {
                return accessToken;
            }

            var refreshedToken = await _oauthClient.GetTokenAsync(cancellationToken);
            _tokenStore.Store(refreshedToken);
            return refreshedToken.AccessToken;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    /// <summary>强制清除当前缓存令牌。</summary>
    public void Invalidate() => _tokenStore.Clear();
}
