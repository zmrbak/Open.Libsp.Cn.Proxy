using FluentValidation;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetCardInfo;

public sealed class GetCardInfoQueryValidator : AbstractValidator<GetCardInfoQuery>
{
    public GetCardInfoQueryValidator()
    {
        RuleFor(query => query.CardMac)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("参数 cardMac 不能为空。")
            .MaximumLength(64).WithMessage("参数 cardMac 长度不能超过 64。");
    }
}
