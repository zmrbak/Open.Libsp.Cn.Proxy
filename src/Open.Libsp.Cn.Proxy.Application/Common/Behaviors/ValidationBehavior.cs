using FluentValidation;
using MediatR;

namespace Open.Libsp.Cn.Proxy.Application.Common.Behaviors;

/// <summary>
/// MediatR 管道中的参数校验行为。
/// <para>
/// 每次发送 Query/Command 时，MediatR 会先执行本行为：
/// 找到所有注册的 <see cref="IValidator{T}"/> 并执行校验；
/// 只要存在错误就抛出 <see cref="ValidationException"/>，
/// 由 Api 层异常中间件转换为 HTTP 400 响应。
/// </para>
/// </summary>
/// <typeparam name="TRequest">MediatR 请求类型。</typeparam>
/// <typeparam name="TResponse">响应类型。</typeparam>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    /// <summary>
    /// 执行所有校验器；通过后调用管道中的下一个处理器。
    /// </summary>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // 如果当前请求没有对应 Validator，则直接继续，不额外分配校验上下文。
        var validators = _validators.ToList();
        if (validators.Count == 0)
        {
            return await next(cancellationToken);
        }

        // 并行执行多个 Validator，并汇总全部错误，便于一次返回所有校验信息。
        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));
        var failures = results
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToList();

        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        return await next(cancellationToken);
    }
}
