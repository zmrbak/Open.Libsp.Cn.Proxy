using MediatR;
using Open.Libsp.Cn.Proxy.Application.Common;

namespace Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

/// <summary>
/// 原生 LSP 读者基础信息查询请求（MediatR Query）。
/// <para>
/// 与云图接口不同，这里字段直接对应 LSP 开放平台请求体；
/// 当前对外 HTTP 入口为云图接口，本用例主要保留给应用层能力与测试使用。
/// </para>
/// </summary>
public sealed record QueryReaderBasicInfoQuery(
    string? Type,
    string? FieldValue,
    string? LibCode,
    bool ContainAttr) : IRequest<LibspResponse<ReaderInfoDto>>;
