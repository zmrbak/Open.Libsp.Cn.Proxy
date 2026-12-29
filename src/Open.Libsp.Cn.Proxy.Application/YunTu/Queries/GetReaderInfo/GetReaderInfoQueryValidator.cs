using FluentValidation;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetReaderInfo;

/// <summary>
/// 按读者编号查询请求的 FluentValidation 校验器。
/// </summary>
public sealed class GetReaderInfoQueryValidator : AbstractValidator<GetReaderInfoQuery>
{
    public GetReaderInfoQueryValidator()
    {
        RuleFor(query => query.ReaderID)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("参数 readerID 不能为空。")
            .MaximumLength(64).WithMessage("参数 readerID 长度不能超过 64。");
    }
}
