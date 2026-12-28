using AutoMapper;
using Open.Libsp.Cn.Proxy.Application.Readers.Queries.QueryReaderBasicInfo;

namespace Open.Libsp.Cn.Proxy.Application.Readers.Mapping;

public sealed class ReaderInfoMappingProfile : Profile
{
    public ReaderInfoMappingProfile()
    {
        CreateMap<ReaderInfoQueryRequest, QueryReaderBasicInfoQuery>()
            .ConstructUsing(source => new QueryReaderBasicInfoQuery(
                source.Type,
                source.FieldValue,
                source.LibCode,
                source.ContainAttr));
    }
}
