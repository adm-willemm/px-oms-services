using BuildingBlocks.Domain.Models.Response;

namespace BuildingBlocks.Infrastructure.HttpClientManager;

public interface IHttpClientService
{
    Task<ExternalApiResponse> CreateRequestAsync<T>(string BaseUrl, string EndPoint, T JsonContent, IDictionary<string, string>? Headers = default);
    Task<ExternalApiResponse> UpdateRequestAsync<T>(string BaseUrl, string EndPoint, T JsonContent, IDictionary<string, string>? Headers = default);
    Task<ExternalApiResponse> GetRequestAsync(string BaseUrl, string EndPoint, IDictionary<string, string>? Headers = default);
    Task<ExternalApiResponse> DeleteRequestAsync(string BaseUrl, string EndPoint, IDictionary<string, string>? Headers = default);
}