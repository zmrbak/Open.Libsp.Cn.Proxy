using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Domain.YunTu;
using Open.Libsp.Cn.Proxy.Infrastructure.YunTu.Mapping;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Infrastructure;

/// <summary>
/// 云图映射层测试：
/// 卡号规范化、LSP 查询工厂、LSP→云图字段/状态映射、云图响应工厂。
/// </summary>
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
        // 8 位内十六进制左补 0 并转大写；非十六进制/空值返回 null。
        Assert.Equal(expected, CardMacNormalizer.Normalize(input));
    }

    [Fact]
    public void QueryFactory_CreatesNormalizedCardInfoQuery()
    {
        // CardInfo 对应 LSP 查询类型 "1"，卡号使用规范化值，libCode 为 null，固定查扩展属性。
        var query = YunTuReaderQueryFactory.CreateCardInfoQuery("AAC68DE");

        Assert.Equal("1", query.Type);
        Assert.Equal("0AAC68DE", query.FieldValue);
        Assert.Null(query.LibCode);
        Assert.True(query.ContainAttr);
    }

    [Fact]
    public void QueryFactory_CreatesReaderInfoQuery()
    {
        // ReaderInfo 对应 LSP 查询类型 "2"（账号），fieldValue 原样传入。
        var query = YunTuReaderQueryFactory.CreateReaderInfoQuery("202510130308");

        Assert.Equal("2", query.Type);
        Assert.Equal("202510130308", query.FieldValue);
        Assert.True(query.ContainAttr);
    }

    [Fact]
    public void ReaderMapper_NormalizesShortCardMacAndMapsFields()
    {
        // 验证字段映射：状态、accountId→readerID、barcode→cardMac、性别、类别、院系优先级。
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
        Assert.Equal("正常(1)", dto.Reason);
        Assert.Equal("202307050111", dto.ReaderId);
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
        // LSP 性别编码 0→男、1→女、空→null。
        var dto = YunTuReaderMapper.Map(new ReaderInfoDto { Gender = lspGender });

        Assert.Equal(expected, dto.Gender);
    }

    [Theory]
    [InlineData("0", 1, "注销(0)")]
    [InlineData("1", 0, "正常(1)")]
    [InlineData("2", 3, "挂失(2)")]
    [InlineData("3", 2, "冻结(3)")]
    [InlineData("9", 8, "其他错误(9)")]
    public void ReaderMapper_MapsPatronStatus(string patronStatus, int expectedStatus, string expectedReason)
    {
        // 验证 status 映射为云图协议状态码，reason 为超星状态描述并附带原始 patronStatus。
        var dto = YunTuReaderMapper.Map(new ReaderInfoDto { PatronStatus = patronStatus });

        Assert.Equal(expectedStatus, dto.Status);
        Assert.Equal(expectedReason, dto.Reason);
    }

    [Fact]
    public void ReaderMapper_WhenAccountIdMissing_LeavesReaderIdNullAndUsesFallbackCardMac()
    {
        // accountId 为空时 readerID 必须为 null（不回退 userId/barcode）；
        // LSP 条码号无法规范化时 cardMac 回退到请求卡号；department 回退到 Department 字段。
        var reader = new ReaderInfoDto
        {
            UserId = 12645,
            UserBarcode = "not-a-mac-value",
            UserAttrs = new ReaderAttributesDto { Department = "测试部门" },
        };

        var dto = YunTuReaderMapper.Map(reader, fallbackCardMac: "0AAC68DE");

        Assert.Null(dto.ReaderId);
        Assert.Equal("0AAC68DE", dto.CardMac);
        Assert.Equal("测试部门", dto.Department);
    }

    [Fact]
    public void ReaderMapper_UsesOnlyTrimmedAccountIdAsReaderId()
    {
        // readerID 只取 accountId 且去除首尾空白，即使存在 userId/barcode 也不使用。
        var reader = new ReaderInfoDto
        {
            AccountId = " 202510130308 ",
            UserId = 12645,
            UserBarcode = "AAC68DE",
        };

        var dto = YunTuReaderMapper.Map(reader);

        Assert.Equal("202510130308", dto.ReaderId);
    }

    [Fact]
    public void ReaderMapper_WhenExpirationDateIsPast_OverridesStatusToInvalid()
    {
        // expirationDate 已过期时，即使 patronStatus 正常、旧 status=0，也应映射为失效(5)。
        var reader = new ReaderInfoDto
        {
            AccountId = "60202200776",
            PatronStatus = "1",
            Status = "0",
            ExpirationDate = "2000-01-01",
        };

        var dto = YunTuReaderMapper.Map(reader);

        Assert.Equal((int)UserStatus.失效, dto.Status);
        Assert.Equal("失效(1)", dto.Reason);
    }

    [Fact]
    public void ReaderMapper_WhenExpirationDateIsFuture_KeepsPatronStatusMapping()
    {
        // 有效期未过期时不覆盖 patronStatus 映射。
        var reader = new ReaderInfoDto
        {
            AccountId = "60202200776",
            PatronStatus = "1",
            ExpirationDate = "2099-12-31",
        };

        var dto = YunTuReaderMapper.Map(reader);

        Assert.Equal((int)UserStatus.正常, dto.Status);
        Assert.Equal("正常(1)", dto.Reason);
    }

    [Fact]
    public void ReaderMapper_WhenPatronStatusIsMissing_MapsToOtherError()
    {
        // 缺少 patronStatus 时不回退读取 status，直接映射为其他错误(8)，描述附带“未提供”。
        var reader = new ReaderInfoDto
        {
            AccountId = "60202200776",
            PatronStatus = null,
            Status = "1",
        };

        var dto = YunTuReaderMapper.Map(reader);

        Assert.Equal((int)UserStatus.其他错误, dto.Status);
        Assert.Equal("其他错误(未提供)", dto.Reason);
    }

    [Fact]
    public void ResponseFactory_CreatesSuccessFailureAndNotFoundResponses()
    {
        // 分别验证正常成功、上游业务失败、未查询到三种响应包装。
        var success = YunTuResponseFactory.Success(new YunTuReaderDto { Status = 0, ReaderId = "1" });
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
        // 读者状态非正常时外层 code=1，msg 取 reason，且 data 仍保留。
        var response = YunTuResponseFactory.Success(new YunTuReaderDto
        {
            Status = 3,
            Reason = "验证",
            ReaderId = "60202200776",
        });

        Assert.Equal(1, response.Code);
        Assert.Equal("验证", response.Msg);
        Assert.Equal(3, response.Data!.Status);
        Assert.Equal("验证", response.Data.Reason);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void ResponseFactory_WhenStatusIsZeroOrTwo_SetsCodeZero(int status)
    {
        // status 为 0（正常）或 2（停用）时外层业务码为 0、msg 为“正常”。
        var response = YunTuResponseFactory.Success(new YunTuReaderDto { Status = status, Reason = "任意说明" });

        Assert.Equal(0, response.Code);
        Assert.Equal("正常", response.Msg);
    }

    [Theory]
    [InlineData(1, "注销")]
    [InlineData(3, "挂失")]
    [InlineData(5, "失效")]
    [InlineData(8, "其他错误")]
    public void ResponseFactory_WhenStatusIsNotSuccess_UsesReasonAsMsg(int status, string reason)
    {
        // 除 0 和 2 外的状态统一 code=1，并使用 reason 作为外层 msg。
        var response = YunTuResponseFactory.Success(new YunTuReaderDto { Status = status, Reason = reason });

        Assert.Equal(1, response.Code);
        Assert.Equal(reason, response.Msg);
    }
}
