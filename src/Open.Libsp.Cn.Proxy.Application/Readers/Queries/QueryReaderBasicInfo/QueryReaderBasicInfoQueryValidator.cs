using FluentValidation;

namespace Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

public sealed class QueryReaderBasicInfoQueryValidator : AbstractValidator<QueryReaderBasicInfoQuery>
{
    private static readonly string[] SupportedTypes = ["1", "2", "3", "4", "5"];

    public QueryReaderBasicInfoQueryValidator()
    {
        RuleFor(query => query.Type)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("读者查询类型 type 不能为空。")
            .Must(type => type is not null && SupportedTypes.Contains(type.Trim()))
            .WithMessage("读者查询类型 type 必须为 1-5。");

        RuleFor(query => query.FieldValue)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("读者查询值 fieldValue 不能为空。");
    }
}
