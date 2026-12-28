using Open.Libsp.Cn.Proxy.Domain.Common;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Domain;

public class YunTuValueObjectTests
{
    [Fact]
    public void CardMac_Create_TrimsValue()
    {
        var cardMac = CardMac.Create("  AAC68DE  ");

        Assert.Equal("AAC68DE", cardMac.Value);
        Assert.Equal("AAC68DE", cardMac.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CardMac_Create_WithBlankValue_ThrowsDomainException(string? value)
    {
        Assert.Throws<DomainException>(() => CardMac.Create(value));
    }

    [Fact]
    public void CardMac_Create_WithTooLongValue_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => CardMac.Create(new string('A', 65)));
    }

    [Fact]
    public void ReaderId_Create_TrimsValue()
    {
        var readerId = ReaderId.Create("  202510130308  ");

        Assert.Equal("202510130308", readerId.Value);
        Assert.Equal("202510130308", readerId.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ReaderId_Create_WithBlankValue_ThrowsDomainException(string? value)
    {
        Assert.Throws<DomainException>(() => ReaderId.Create(value));
    }

    [Fact]
    public void ReaderId_Create_WithTooLongValue_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => ReaderId.Create(new string('1', 65)));
    }
}
