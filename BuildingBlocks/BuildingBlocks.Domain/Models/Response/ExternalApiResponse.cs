using BuildingBlocks.Domain.Constants;

namespace BuildingBlocks.Domain.Models.Response;

public class ExternalApiResponse : BaseApiResponse<string>
{

    public static ExternalApiResponse FromBaseResponse(HttpResponseMessage httpResponse) => new()
    {
        Success = httpResponse.IsSuccessStatusCode,
        StatusCode = (int)httpResponse.StatusCode,
        Data = GetStringResponse(httpResponse).Result
    };

    public static ExternalApiResponse GetExceptionResponse(Exception httpException) => new()
    {
        Success = false,
        Errors = { httpException.Message },
        StatusCode = ApiStatusConstants.InternalServerError,
        Data = default
    };


    private static async Task<string> GetStringResponse(HttpResponseMessage response)
    {
        if (response.Content != null)
        {
            return await response.Content.ReadAsStringAsync();
        }
        return string.Empty;
    }
}


