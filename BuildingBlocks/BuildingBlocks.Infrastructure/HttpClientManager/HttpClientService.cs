using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using System.Text;

namespace BuildingBlocks.Infrastructure.HttpClientManager;

public class HttpClientService : IHttpClientService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private HttpResponseMessage jsonResponse = new();

    public HttpClientService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ExternalApiResponse> CreateRequestAsync<T>(string BaseUrl, string EndPoint, T JsonContent, IDictionary<string, string>? Headers = default)
    {
        var httpClient = _httpClientFactory.CreateClient(BaseUrl);

        ConfigureClient(httpClient, BaseUrl, Headers);

        try
        {
            jsonResponse = await httpClient.PostAsync(BaseUrl + EndPoint, await FormatContent(JsonContent));
            return ExternalApiResponse.FromBaseResponse(jsonResponse);
        }
        catch (Exception ex)
        {
            return ExternalApiResponse.GetExceptionResponse(ex);
        }

    }

    public async Task<ExternalApiResponse> UpdateRequestAsync<T>(string BaseUrl, string EndPoint, T JsonContent, IDictionary<string, string>? Headers = default)
    {
        var httpClient = _httpClientFactory.CreateClient(BaseUrl);

        ConfigureClient(httpClient, BaseUrl, Headers);

        try
        {
            jsonResponse = await httpClient.PutAsync(BaseUrl + EndPoint, await FormatContent(JsonContent));
            return ExternalApiResponse.FromBaseResponse(jsonResponse);
        }
        catch (Exception ex)
        {
            return ExternalApiResponse.GetExceptionResponse(ex);
        }

    }

    public async Task<ExternalApiResponse> DeleteRequestAsync(string BaseUrl, string EndPoint, IDictionary<string, string>? Headers = default)
    {
        var httpClient = _httpClientFactory.CreateClient(BaseUrl);

        ConfigureClient(httpClient, BaseUrl, Headers);

        try
        {
            jsonResponse = await httpClient.DeleteAsync(BaseUrl + EndPoint);
            return ExternalApiResponse.FromBaseResponse(jsonResponse);
        }
        catch (Exception ex)
        {
            return ExternalApiResponse.GetExceptionResponse(ex);
        }

    }

    public async Task<ExternalApiResponse> GetRequestAsync(string BaseUrl, string EndPoint, IDictionary<string, string>? Headers = default)
    {
        var httpClient = _httpClientFactory.CreateClient(BaseUrl);

        ConfigureClient(httpClient, BaseUrl, Headers);

        try
        {
            jsonResponse = await httpClient.GetAsync(BaseUrl + EndPoint);
            return ExternalApiResponse.FromBaseResponse(jsonResponse);

        }
        catch (Exception ex)
        {
            return ExternalApiResponse.GetExceptionResponse(ex);
        }

    }


    private void ConfigureClient(HttpClient httpClient, string BaseUrl, IDictionary<string, string>? Headers = default)
    {
        if (Headers?.Count > 0)
        {
            foreach (var key in Headers.Keys)
            {
                httpClient.DefaultRequestHeaders.Add(key, Headers[key]);
            }
        }

        httpClient.BaseAddress = new Uri(BaseUrl);
    }

    private static async Task<ByteArrayContent> FormatContent<T>(T content)
    {
        var json = content.SerializeJson();

        var buffer = Encoding.UTF8.GetBytes(json);
        var byteContent = new ByteArrayContent(buffer);

        byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

        return await Task.FromResult(byteContent);
    }

}

