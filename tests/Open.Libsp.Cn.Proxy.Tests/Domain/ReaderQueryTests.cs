using Open.Libsp.Cn.Proxy.Domain.Common;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Domain;

/// <summary>
/// 领域值对象 <see cref="ReaderQuery"/> 的单元测试：
/// 校验字段规范化与非法输入（type 不在 1-5、fieldValue 为空）的领域异常。
/// </summary>
public class ReaderQueryTests
{
    [Fact]
    public void Create_TrimsValues_AndNormalizesEmptyLibCode()
    {
        // 验证合法输入会去除首尾空白，空白 libCode 归一化为 null。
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
        // type 只允许 1-5，空值/0/6 都应抛出 DomainException。
        Assert.Throws<DomainException>(() => ReaderQuery.Create(type, "12645", null, false));
    }

    [Fact]
    public void Create_WithEmptyFieldValue_ThrowsDomainException()
    {
        // fieldValue 仅包含空白也应视为空，抛出 DomainException。
        Assert.Throws<DomainException>(() => ReaderQuery.Create("3", "  ", null, false));
    }
}
