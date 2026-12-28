namespace Open.Libsp.Cn.Proxy.Application.Common;

public sealed class LibspApiException : Exception
{
    public LibspApiException(string message, int? errorCode = null, Exception? innerException = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }

    public int? ErrorCode { get; }
}
