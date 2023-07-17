using BuildingBlocks.Domain.Constants;

namespace BuildingBlocks.Domain.Models.Response;

public class ExternalApiResponse : OMSResponse
{

    public static ExternalApiResponse FromBaseResponse(HttpResponseMessage httpResponse) => new()
    {
        Status = httpResponse.IsSuccessStatusCode,
        ResponseCode = (int)httpResponse.StatusCode,
        ResponseData = GetStringResponse(httpResponse).Result
    };

    public static ExternalApiResponse GetExceptionResponse(Exception httpException) => new()
    {
        Status = false,
        ResponseMessage = httpException.Message,
        ResponseCode = ApiStatusConstants.InternalServerError,
        ResponseData = default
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


