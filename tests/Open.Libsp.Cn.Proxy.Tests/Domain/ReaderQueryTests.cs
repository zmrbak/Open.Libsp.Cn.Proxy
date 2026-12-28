using Open.Libsp.Cn.Proxy.Domain.Common;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Domain;

public class ReaderQueryTests
{
    [Fact]
    public void Create_TrimsValues_AndNormalizesEmptyLibCode()
    {
        var query = ReaderQuery.Create(" 3 ", " 12645 ", "  ", true);

        Assert.Equal("3", query.Type);
        Assert.Equal("12645", query.FieldValue);
        Assert.Null(query.LibCode);
        Assert.True(query.ContainAttr);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("6")]
    public void Create_WithInvalidType_ThrowsDomainException(string? type)
    {
        Assert.Throws<DomainException>(() => ReaderQuery.Create(type, "12645", null, false));
    }

    [Fact]
    public void Create_WithEmptyFieldValue_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => ReaderQuery.Create("3", "  ", null, false));
    }
}
