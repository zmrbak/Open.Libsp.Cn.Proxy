namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Authentication;

public sealed class LibspTokenStore
{
    private static readonly TimeSpan ExpirySafetyMargin = TimeSpan.FromSeconds(30);

    private readonly object _sync = new();
    private string? _accessToken;
    private DateTimeOffset _expiresAtUtc;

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

    public void Store(LibspToken token)
    {
        lock (_sync)
        {
            _accessToken = token.AccessToken;
            _expiresAtUtc = token.ExpiresAtUtc;
        }
    }

    public void Clear()
    {
        lock (_sync)
        {
            _accessToken = null;
            _expiresAtUtc = DateTimeOffset.MinValue;
        }
    }
}
