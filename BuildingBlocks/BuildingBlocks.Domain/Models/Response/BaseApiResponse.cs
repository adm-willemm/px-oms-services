using BuildingBlocks.Domain.Constants;
using System.Text.Json;

namespace BuildingBlocks.Domain.Models.Response;

public class BaseApiResponse<T>
{
    public bool Success { get; set; }
    public object? Data { get; set; }
    public int StatusCode { get; set; }
    public List<string>? Errors { get; set; }

    public override string ToString() => JsonSerializer.Serialize(this);

    public static BaseApiResponse<T> SuccessResponse(T data)
    {
        return new BaseApiResponse<T>
        {
            Success = true,
            Data = data
        };
    }

    public static BaseApiResponse<T> ErrorResponse(string errorMessage)
    {
        return new BaseApiResponse<T>
        {
            Success = false,
            Errors = new List<string> { errorMessage }
        };
    }

    public static BaseApiResponse<T> ErrorResponse(List<string> errorMessages)
    {
        return new BaseApiResponse<T>
        {
            Success = false,
            Errors = errorMessages
        };
    }

    public static BaseApiResponse<T> ExceptionResponse(int code = 500, string? errorMessage = "")
    {
        return new BaseApiResponse<T>
        {
            Success = false,
            StatusCode = code,
            Errors = { errorMessage ?? ApiResponseMessages.DefaultMessages[code] }
        };
    }
     
    public static BaseApiResponse<T> CustomResponse(bool isSuccess, T? data = default, string? message = "")  
    {
        if (isSuccess)
        {
            return BaseApiResponse<T>.SuccessResponse(data);
        }
        return BaseApiResponse<T>.ErrorResponse(string.IsNullOrWhiteSpace(message) ? "Operation Failed" : message);
    }

    public static BaseApiResponse<T> CustomExistsResponse(object? data = default) 
    {
        bool hasData = data != null;
        int statusCode = hasData ? ApiStatusConstants.OK : ApiStatusConstants.NotFound;

        return new BaseApiResponse<T> 
        {
            Success = hasData,
            StatusCode = statusCode
        };
    }

    public static BaseApiResponse<T> CustomExistsResponse(bool hasRecords, object? data = null)
    {
        int statusCode = hasRecords ? ApiStatusConstants.OK : ApiStatusConstants.NotFound;

        return new BaseApiResponse<T>
        {
            Success = hasRecords,
            StatusCode = statusCode,
            Data = data
        };
    }

}


