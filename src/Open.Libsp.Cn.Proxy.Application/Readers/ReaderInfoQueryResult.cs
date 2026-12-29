namespace Open.Libsp.Cn.Proxy.Application.Readers;

/// <summary>
/// LSP 读者基础信息查询的业务结果。
/// <para>
/// 与直接抛异常区分：上游返回“查询失败/读者不存在”等业务失败时，
/// 通过 <see cref="Success"/>、<see cref="ErrorCode"/>、<see cref="Message"/> 表达，
/// 便于上层根据业务语义映射为云图失败响应。
/// </para>
/// </summary>
/// <param name="Success">业务是否成功。</param>
/// <param name="ErrorCode">业务错误码，成功时为 0。</param>
/// <param name="Message">提示信息。</param>
/// <param name="Data">读者数据；未找到或失败时可为 null。</param>
public sealed record ReaderInfoQueryResult(bool Success, int ErrorCode, string? Message, ReaderInfoDto? Data);
