namespace Open.Libsp.Cn.Proxy.Domain.YunTu;

/// <summary>
/// 云图读者状态码。
/// <para>
/// 当前只保留通过 LSP <c>patronStatus</c> 能映射出的状态：
/// <c>patronStatus "0" -> 注销(1)</c>、
/// <c>"1" -> 正常(0)</c>、
/// <c>"2" -> 挂失(3)</c>、
/// <c>"3" -> 过期(4)</c>、
/// 其他值/缺失 -> 其他错误(8)。
/// </para>
/// <para>
/// 数值显式写成云图协议约定值，避免删除中间枚举项时导致后续状态码发生偏移。
/// </para>
/// </summary>
public enum UserStatus
{
    /// <summary>正常（LSP patronStatus "1"）。</summary>
    正常 = 0,

    /// <summary>注销（LSP patronStatus "0"）。</summary>
    注销 = 1,

    /// <summary>挂失（LSP patronStatus "2"）。</summary>
    挂失 = 3,

    /// <summary>过期（LSP patronStatus "3"）。</summary>
    过期 = 4,

    /// <summary>无法识别的 patronStatus 或缺少 patronStatus 时的兜底状态。</summary>
    其他错误 = 8,
}
