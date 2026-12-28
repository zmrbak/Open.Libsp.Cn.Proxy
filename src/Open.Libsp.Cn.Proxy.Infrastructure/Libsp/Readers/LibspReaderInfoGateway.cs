using System.Text.Json.Serialization;
using Open.Libsp.Cn.Proxy.Application.Readers;
using Open.Libsp.Cn.Proxy.Domain.Readers;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Endpoints;
using Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Http;

namespace Open.Libsp.Cn.Proxy.Infrastructure.Libsp.Readers;

public sealed class LibspReaderInfoGateway : IReaderInfoGateway
{
    private readonly LibspApiClient _apiClient;

    public LibspReaderInfoGateway(LibspApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<ReaderInfoQueryResult> GetBasicInfoAsync(
        ReaderQuery query,
        CancellationToken cancellationToken = default)
    {
        var payload = new BasicInfoPayload(query.Type, query.FieldValue, query.LibCode, query.ContainAttr);
        var response = await _apiClient.PostAsync<ReaderInfoDto>(
            LibspApiEndpoints.ReaderBasicInfo,
            payload,
            cancellationToken);

        return new ReaderInfoQueryResult(response.Success, response.ErrorCode, response.Message, response.Data);
    }

    private sealed record BasicInfoPayload(
        [property: JsonPropertyName("type")] string Type,
        [property: JsonPropertyName("fieldValue")] string FieldValue,
        [property: JsonPropertyName("libCode")] string? LibCode,
        [property: JsonPropertyName("containAttr")] bool ContainAttr);
}
