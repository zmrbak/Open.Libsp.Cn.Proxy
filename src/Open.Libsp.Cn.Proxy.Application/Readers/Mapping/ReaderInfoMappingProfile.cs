using AutoMapper;
using Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

namespace Open.Libsp.Cn.Proxy.Application.Readers.Mapping;

/// <summary>
/// AutoMapper 映射配置。
/// <para>
/// 将 LSP 请求 DTO <see cref="ReaderInfoQueryRequest"/> 映射为 MediatR 查询对象
/// <see cref="QueryReaderBasicInfoQuery"/>。云图主链路直接在 Handler 中构造 Query，
/// 此映射用于原生 LSP 查询用例及对应测试。
/// </para>
/// </summary>
public sealed class ReaderInfoMappingProfile : Profile
{
    public ReaderInfoMappingProfile()
    {
        // 使用构造函数显式映射，避免属性名大小写/命名差异导致隐式映射遗漏。
        CreateMap<ReaderInfoQueryRequest, QueryReaderBasicInfoQuery>()
            .ConstructUsing(source => new QueryReaderBasicInfoQuery(
                source.Type,
                source.FieldValue,
                source.LibCode,
                source.ContainAttr));
    }
}
