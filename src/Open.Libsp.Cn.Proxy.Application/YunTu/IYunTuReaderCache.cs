namespace Open.Libsp.Cn.Proxy.Application.YunTu;

public interface IYunTuReaderCache
{
    YunTuResponse<YunTuReaderDto>? Get(string key);

    void Set(string key, YunTuResponse<YunTuReaderDto> response);
}
