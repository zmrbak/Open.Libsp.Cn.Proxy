using FluentValidation;

namespace Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetCardInfo;

/// <summary>
/// 按卡号查询请求的 FluentValidation 校验器。
/// 在 MediatR 管道中由 <c>ValidationBehavior</c> 自动执行。
/// </summary>
public sealed class GetCardInfoQueryValidator : AbstractValidator<GetCardInfoQuery>
{
    public GetCardInfoQueryValidator()
    {
        RuleFor(query => query.CardMac)
            .Cascade(CascadeMode.Stop) // 为空时不再继续检查最大长度，返回更直接的单条错误。
            .NotEmpty().WithMessage("参数 cardMac 不能为空。")
            .MaximumLength(64).WithMessage("参数 cardMac 长度不能超过 64。");
    }
}
