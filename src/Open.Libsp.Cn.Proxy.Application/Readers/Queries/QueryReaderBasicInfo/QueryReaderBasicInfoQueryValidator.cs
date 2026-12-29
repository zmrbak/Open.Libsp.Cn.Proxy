using FluentValidation;

namespace Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

/// <summary>
/// 原生 LSP 读者基础信息查询的参数校验器。
/// </summary>
public sealed class QueryReaderBasicInfoQueryValidator : AbstractValidator<QueryReaderBasicInfoQuery>
{
    /// <summary>LSP 支持的查询类型：1 证号、2 账号、3 读者编号、4 身份证号、5 动态二维码。</summary>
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
