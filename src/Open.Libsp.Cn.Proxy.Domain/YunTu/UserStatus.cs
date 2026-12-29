namespace Open.Libsp.Cn.Proxy.Domain.YunTu;

/// <summary>
/// 云图读者状态码（对外协议数值）。
/// <para>
/// <c>status</c> 使用云图协议约定值，而注意区分超星 <c>patronStatus</c> 原始编码：
/// <list type="bullet">
///   <item><description>云图 status 0 正常 ← 超星 patronStatus "1"；</description></item>
///   <item><description>云图 status 1 注销 ← 超星 patronStatus "0"；</description></item>
///   <item><description>云图 status 2 停用 ← 超星 patronStatus "3"（超星称“冻结”）；</description></item>
///   <item><description>云图 status 3 挂失 ← 超星 patronStatus "2"；</description></item>
///   <item><description>云图 status 5 失效 ← 超星 expirationDate 已过期（覆盖 patronStatus 状态）；</description></item>
///   <item><description>其他值/缺失 → 云图 status 8 其他错误。</description></item>
/// </list>
/// </para>
/// <para>
/// 描述 <c>reason</c> 使用超星的状态描述，并附带原始 patronStatus 值。
/// </para>
/// </summary>
public enum UserStatus
{
    /// <summary>正常（云图状态码 0，对应超星 patronStatus "1"）。</summary>
    正常 = 0,

    /// <summary>注销（云图状态码 1，对应超星 patronStatus "0"）。</summary>
    注销 = 1,

    /// <summary>停用（云图状态码 2，对应超星 patronStatus "3"，超星描述为“冻结”）。</summary>
    停用 = 2,

    /// <summary>挂失（云图状态码 3，对应超星 patronStatus "2"）。</summary>
    挂失 = 3,

    /// <summary>失效（云图状态码 5，由超星 expirationDate 已过期推导，优先于 patronStatus）。</summary>
    失效 = 5,

    /// <summary>无法识别的 patronStatus 或缺少 patronStatus 时的兜底状态（云图状态码 8）。</summary>
    其他错误 = 8,
}
