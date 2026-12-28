using FluentValidation;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetReaderInfo;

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
