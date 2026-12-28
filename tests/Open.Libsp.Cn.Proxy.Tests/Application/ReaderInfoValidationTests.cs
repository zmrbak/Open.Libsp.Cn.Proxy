using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging.Abstractions;
using Open.Libsp.Cn.Proxy.Application.Common;
using Open.Libsp.Cn.Proxy.Application.Common.Behaviors;
using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Application.Readers.Mapping;
using Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;
using Xunit;

namespace Open.Libsp.Cn.Proxy.Tests.Application;

public class ReaderInfoValidationTests
{
    private readonly QueryReaderBasicInfoQueryValidator _validator = new();

    [Fact]
    public async Task Validator_PassesForValidQuery()
    {
        var result = await _validator.ValidateAsync(new QueryReaderBasicInfoQuery("3", "12645", "0000000000", true), TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("9")]
    public async Task Validator_RejectsInvalidType(string? type)
    {
        var result = await _validator.ValidateAsync(new QueryReaderBasicInfoQuery(type, "12645", null, false), TestContext.Current.CancellationToken);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(QueryReaderBasicInfoQuery.Type));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validator_RejectsEmptyFieldValue(string? fieldValue)
    {
        var result = await _validator.ValidateAsync(new QueryReaderBasicInfoQuery("3", fieldValue, null, false), TestContext.Current.CancellationToken);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(QueryReaderBasicInfoQuery.FieldValue));
    }

    [Fact]
    public void MappingProfile_MapsRequestToQuery()
    {
        var configuration = new MapperConfiguration(
            cfg => cfg.AddProfile<ReaderInfoMappingProfile>(),
            NullLoggerFactory.Instance);
        var mapper = configuration.CreateMapper();

        var query = mapper.Map<QueryReaderBasicInfoQuery>(new ReaderInfoQueryRequest
        {
            Type = "3",
            FieldValue = "12645",
            LibCode = "0000000000",
            ContainAttr = true,
        });

        Assert.Equal("3", query.Type);
        Assert.Equal("12645", query.FieldValue);
        Assert.Equal("0000000000", query.LibCode);
        Assert.True(query.ContainAttr);
    }

    [Fact]
    public async Task ValidationBehavior_ThrowsValidationException_WhenInvalid()
    {
        var behavior = new ValidationBehavior<QueryReaderBasicInfoQuery, LibspResponse<ReaderInfoDto>>(
            [new QueryReaderBasicInfoQueryValidator()]);
        var nextCalled = false;

        await Assert.ThrowsAsync<ValidationException>(() => behavior.Handle(
            new QueryReaderBasicInfoQuery("9", "12645", null, false),
            _ =>
            {
                nextCalled = true;
                return Task.FromResult(new LibspResponse<ReaderInfoDto>(true, 0, "ok", null));
            },
            CancellationToken.None));

        Assert.False(nextCalled);
    }
}
