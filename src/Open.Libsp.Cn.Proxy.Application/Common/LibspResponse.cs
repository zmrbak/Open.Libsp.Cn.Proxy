namespace Open.Libsp.Cn.Proxy.Application.Common;

/// <summary>
/// LSP 风格的统一业务响应包装。
/// <para>
/// 用于原生 LSP 读者查询用例的返回；云图接口使用自己的
/// <c>YunTuResponse&lt;T&gt;</c>（code/msg/data）格式。
/// </para>
/// </summary>
/// <typeparam name="T">业务数据类型。</typeparam>
/// <param name="Success">本次调用是否成功。</param>
/// <param name="ErrCode">错误码，成功时为 0。</param>
/// <param name="Message">提示信息。</param>
/// <param name="Data">业务数据，失败时可能为 null。</param>
public sealed record LibspResponse<T>(bool Success, int ErrCode, string? Message, T? Data);
