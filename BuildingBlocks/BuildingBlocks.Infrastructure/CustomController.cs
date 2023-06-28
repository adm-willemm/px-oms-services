using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Infrastructure;

public class CustomController : ControllerBase
{
    public ObjectResult CustomResponse(int code, string? errorMessage = "", object? data = null)
    {
        return StatusCode(
            ApiStatusConstants.InternalServerError, new
            {
                responseCode = code,
                responseMessage = string.IsNullOrWhiteSpace(errorMessage) ? ApiResponseMessages.DefaultMessages[code] : errorMessage,
                responseData = data
            });
    }
}
 

