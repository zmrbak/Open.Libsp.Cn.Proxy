namespace Open.Libsp.Cn.Proxy.Domain.Common;

public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
