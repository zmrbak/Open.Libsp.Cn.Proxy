namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;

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

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (_tokenStore.TryGetValidToken(out var accessToken))
        {
            return accessToken;
        }

        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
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

    public void Invalidate() => _tokenStore.Clear();
}
