using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Infrastructure;

public class YunTuReaderMappingTests
{
    [Theory]
    [InlineData("AAC68DE", "0AAC68DE")]
    [InlineData("aac68de", "0AAC68DE")]
    [InlineData("55345A24", "55345A24")]
    [InlineData("not-a-mac-value", null)]
    [InlineData("", null)]
    public void CardMacNormalizer_NormalizesHexCardMac(string input, string? expected)
    {
        Assert.Equal(expected, CardMacNormalizer.Normalize(input));
    }

    [Fact]
    public void QueryFactory_CreatesNormalizedCardInfoQuery()
    {
        var query = YunTuReaderQueryFactory.CreateCardInfoQuery("AAC68DE");

        Assert.Equal("1", query.Type);
        Assert.Equal("0AAC68DE", query.FieldValue);
        Assert.Null(query.LibCode);
        Assert.True(query.ContainAttr);
    }

    [Fact]
    public void QueryFactory_CreatesReaderInfoQuery()
    {
        var query = YunTuReaderQueryFactory.CreateReaderInfoQuery("202510130308");

        Assert.Equal("2", query.Type);
        Assert.Equal("202510130308", query.FieldValue);
        Assert.True(query.ContainAttr);
    }

    [Fact]
    public void ReaderMapper_NormalizesShortCardMacAndMapsFields()
    {
        var reader = new ReaderInfoDto
        {
            AccountId = "202307050111",
            UserBarcode = "aac68de",
            Name = "刘轩彤",
            Gender = "1",
            PatronStatus = "1",
            UserGroupName = "本专科生",
            UserAttrs = new ReaderAttributesDto
            {
                Department = "测试部门",
                CollegeDept = "管理科学学院",
                Unit = "测试单位",
            },
        };

        var dto = YunTuReaderMapper.Map(reader);

        Assert.Equal(0, dto.Status);
        Assert.Equal("正常", dto.Reason);
        Assert.Equal("202307050111", dto.ReaderID);
        Assert.Equal("0AAC68DE", dto.CardMac);
        Assert.Equal("刘轩彤", dto.UserName);
        Assert.Equal("女", dto.Gender);
        Assert.Equal("本专科生", dto.UserClass);
        Assert.Equal("管理科学学院", dto.Department);
    }

    [Theory]
    [InlineData("0", "男")]
    [InlineData("1", "女")]
    [InlineData(null, null)]
    public void ReaderMapper_MapsGender(string? lspGender, string? expected)
    {
        var dto = YunTuReaderMapper.Map(new ReaderInfoDto { Gender = lspGender });

        Assert.Equal(expected, dto.Gender);
    }

    [Theory]
    [InlineData("0", 1, "注销")]
    [InlineData("1", 0, "正常")]
    [InlineData("2", 3, "挂失")]
    [InlineData("3", 4, "过期")]
    [InlineData("9", 8, "其他错误")]
    public void ReaderMapper_MapsPatronStatus(string patronStatus, int expectedStatus, string expectedReason)
    {
        var dto = YunTuReaderMapper.Map(new ReaderInfoDto { PatronStatus = patronStatus });

        Assert.Equal(expectedStatus, dto.Status);
        Assert.Equal(expectedReason, dto.Reason);
    }

    [Fact]
    public void ReaderMapper_WhenAccountIdMissing_LeavesReaderIdNullAndUsesFallbackCardMac()
    {
        var reader = new ReaderInfoDto
        {
            UserId = 12645,
            UserBarcode = "not-a-mac-value",
            UserAttrs = new ReaderAttributesDto { Department = "测试部门" },
        };

        var dto = YunTuReaderMapper.Map(reader, fallbackCardMac: "0AAC68DE");

        Assert.Null(dto.ReaderID);
        Assert.Equal("0AAC68DE", dto.CardMac);
        Assert.Equal("测试部门", dto.Department);
    }

    [Fact]
    public void ReaderMapper_UsesOnlyTrimmedAccountIdAsReaderId()
    {
        var reader = new ReaderInfoDto
        {
            AccountId = " 202510130308 ",
            UserId = 12645,
            UserBarcode = "AAC68DE",
        };

        var dto = YunTuReaderMapper.Map(reader);

        Assert.Equal("202510130308", dto.ReaderID);
    }

    [Fact]
    public void ReaderMapper_UsesOnlyPatronStatusEvenWhenExpirationDateIsPast()
    {
        var reader = new ReaderInfoDto
        {
            AccountId = "60202200776",
            PatronStatus = "1",
            Status = "0",
            ExpirationDate = "2000-01-01",
        };

        var dto = YunTuReaderMapper.Map(reader);

        Assert.Equal((int)UserStatus.正常, dto.Status);
        Assert.Equal("正常", dto.Reason);
    }

    [Fact]
    public void ReaderMapper_WhenPatronStatusIsMissing_MapsToOtherError()
    {
        var reader = new ReaderInfoDto
        {
            AccountId = "60202200776",
            PatronStatus = null,
            Status = "1",
        };

        var dto = YunTuReaderMapper.Map(reader);

        Assert.Equal((int)UserStatus.其他错误, dto.Status);
        Assert.Equal("其他错误", dto.Reason);
    }

    [Fact]
    public void ResponseFactory_CreatesSuccessFailureAndNotFoundResponses()
    {
        var success = YunTuResponseFactory.Success(new YunTuReaderDto { Status = 0, ReaderID = "1" });
        var failure = YunTuResponseFactory.FromFailure(new ReaderInfoQueryResult(false, 1001, "读者信息不存在", null));
        var notFound = YunTuResponseFactory.NotFound();

        Assert.Equal((0, "正常"), (success.Code, success.Msg));
        Assert.NotNull(success.Data);
        Assert.Equal((1001, "读者信息不存在"), (failure.Code, failure.Msg));
        Assert.Null(failure.Data);
        Assert.Equal((1, "未查询到读者信息"), (notFound.Code, notFound.Msg));
    }

    [Fact]
    public void ResponseFactory_WhenReaderStatusIsNotNormal_SetsCodeOneAndMsgToReason()
    {
        var response = YunTuResponseFactory.Success(new YunTuReaderDto
        {
            Status = 4,
            Reason = "验证",
            ReaderID = "60202200776",
        });

        Assert.Equal(1, response.Code);
        Assert.Equal("验证", response.Msg);
        Assert.Equal(4, response.Data!.Status);
        Assert.Equal("验证", response.Data.Reason);
    }

    [Theory]
    [InlineData(1, "注销")]
    [InlineData(3, "挂失")]
    [InlineData(4, "过期")]
    [InlineData(8, "其他错误")]
    public void ResponseFactory_WhenStatusIsNotNormal_UsesReasonAsMsg(int status, string reason)
    {
        var response = YunTuResponseFactory.Success(new YunTuReaderDto { Status = status, Reason = reason });

        Assert.Equal(1, response.Code);
        Assert.Equal(reason, response.Msg);
    }
}
