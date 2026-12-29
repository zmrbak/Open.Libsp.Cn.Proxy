using Open.Libsp.Cn.Proxy.Domain.Common;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Domain;

/// <summary>
/// 云图领域值对象（<see cref="CardMac"/>、<see cref="ReaderId"/>）的校验测试。
/// 覆盖 trim 规范化、空白值与超长输入。
/// </summary>
public class YunTuValueObjectTests
{
    [Fact]
    public void CardMac_Create_TrimsValue()
    {
        // 卡号创建时会去除首尾空白，ToString 返回规范化后的值。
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
        // 空/空白卡号违反领域约束。
        Assert.Throws<DomainException>(() => CardMac.Create(value));
    }

    [Fact]
    public void CardMac_Create_WithTooLongValue_ThrowsDomainException()
    {
        // 长度上限 64，65 位应被拒绝。
        Assert.Throws<DomainException>(() => CardMac.Create(new string('A', 65)));
    }

    [Fact]
    public void ReaderId_Create_TrimsValue()
    {
        // 读者编号创建时去除首尾空白。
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
        // 空/空白读者编号违反领域约束。
        Assert.Throws<DomainException>(() => ReaderId.Create(value));
    }

    [Fact]
    public void ReaderId_Create_WithTooLongValue_ThrowsDomainException()
    {
        // 长度上限 64，65 位应被拒绝。
        Assert.Throws<DomainException>(() => ReaderId.Create(new string('1', 65)));
    }
}
