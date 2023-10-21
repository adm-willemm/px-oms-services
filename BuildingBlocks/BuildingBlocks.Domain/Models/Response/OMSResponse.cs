using BuildingBlocks.Domain.Constants;
using System.Collections;
using System.Text.Json;

namespace BuildingBlocks.Domain.Models.Response;

public class OMSResponse
{
    public bool Status { get; set; }
    public int ResponseCode { get; set; }
    public string? ResponseMessage { get; set; }
    public object? ResponseData { get; set; }

    public override string ToString() => JsonSerializer.Serialize(this);       

    public static OMSResponse SuccessResponse(object? data)
    {
        return new OMSResponse
        {
            Status = true,
            ResponseData = data,
            ResponseCode = ApiStatusConstants.OK
        };
    }

    public static OMSResponse CreatedResponse(object? data)
    {
        return new OMSResponse
        {
            Status = true,
            ResponseData = data,
            ResponseCode = ApiStatusConstants.Created
        };
    }

    public static OMSResponse ErrorResponse(string errorMessage)
    {
        return new OMSResponse
        {
            Status = false,
            ResponseMessage = errorMessage,
            ResponseCode = ApiStatusConstants.InternalServerError,
            ResponseData = errorMessage
        };
    }

    public static OMSResponse ExceptionResponse(string? errorMessage = "")
    {
        return new OMSResponse
        {
            Status = false,
            ResponseCode = ApiStatusConstants.InternalServerError,
            ResponseMessage = errorMessage ?? ApiResponseMessages.DefaultMessages[ApiStatusConstants.InternalServerError]
        };
    }
    public static OMSResponse BadRequestResponse(string? errorMessage = "")
    {
        return new OMSResponse
        {
            Status = false,
            ResponseCode = ApiStatusConstants.BadRequest,
            ResponseMessage = errorMessage ?? ApiResponseMessages.DefaultMessages[ApiStatusConstants.BadRequest]
        };
    }

    public static OMSResponse BadRequestResponse(object data)
    {
        return new OMSResponse
        {
            Status = false,
            ResponseData = data,
            ResponseCode = ApiStatusConstants.BadRequest
        };
    }

    public static OMSResponse UnauthorizedResponse(int code, string? errorMessage = "") 
    {
        return new OMSResponse
        {
            Status = false,
            ResponseCode = code,
            ResponseMessage = errorMessage ?? ApiResponseMessages.DefaultMessages[code]
        };
    }

    public static OMSResponse CustomResponse(bool isSuccess, object? data = null, string? message = "")
    {
        if (isSuccess)
        {
            return OMSResponse.SuccessResponse(data);
        }
        return OMSResponse.ErrorResponse(string.IsNullOrWhiteSpace(message) ? "Operation Failed" : message);
    }

    public static OMSResponse RecordExistsConflictResponse(object data, string msg = "")
    {
        return new OMSResponse
        {
            Status = false,
            ResponseCode = ApiStatusConstants.Conflict,
            ResponseMessage = !string.IsNullOrEmpty(msg) ? msg : "Information Already Exists",
            ResponseData = data
        };
    }
    public static OMSResponse CustomObjectExistsResponse(object data)
    {
        return new OMSResponse
        {
            Status = false,
            ResponseCode = ApiStatusConstants.Conflict,
            ResponseMessage = "Information Already Exists",
            ResponseData = data
        };
    }

    public static OMSResponse CustomExistsResponse(ICollection? data = null)
    {

        bool isSuccess = data?.Count > 0;
        int statusCode = isSuccess ? ApiStatusConstants.OK : ApiStatusConstants.NotFound;

        return new OMSResponse
        {
            Status = isSuccess,
            ResponseCode = statusCode,
            ResponseMessage = isSuccess ? "Record(s) Found" : "No record(s) found",
            ResponseData = data,
        };
    }

    public static OMSResponse CustomExistsResponse<T>(ICollection<T>? data)
    {
        bool isSuccess = data?.Count > 0;
        int statusCode = isSuccess ? ApiStatusConstants.OK : ApiStatusConstants.NotFound;

        return new OMSResponse
        {
            Status = isSuccess,
            ResponseCode = statusCode,
            ResponseMessage = isSuccess ? "Record(s) Found" : "No record(s) found",
            ResponseData = data,
        };
    }

    public static OMSResponse CustomExistsResponse<T>(T? data)
    {
        bool isSuccess = data is not null;
        int statusCode = isSuccess ? ApiStatusConstants.OK : ApiStatusConstants.NotFound;

        return new OMSResponse
        {
            Status = isSuccess,
            ResponseCode = statusCode,
            ResponseMessage = isSuccess ? "Record(s) Found" : "No record(s) found",
            ResponseData = data,
        };
    }    
    
    public static OMSResponse CustomExistsResponse<T>(T? data, string errMessage = "")
    {
        bool isSuccess = data is not null;
        int statusCode = isSuccess ? ApiStatusConstants.OK : ApiStatusConstants.NotFound;

        return new OMSResponse
        {
            Status = isSuccess,
            ResponseCode = statusCode,
            ResponseMessage = string.IsNullOrEmpty(errMessage) ? isSuccess ? "Record(s) Found" : "No record(s) found" : errMessage,
            ResponseData = data,
        };
    }

    public static OMSResponse CustomExistsResponse<T>(List<T>? data)
    {
        bool isSuccess = data.Count > 0;
        return GetFoundResponse(data, isSuccess);
    }

    public static OMSResponse CustomExistsResponse<T>(IEnumerable<T>? data)
    {
        var newData = data?.ToList();
        bool isSuccess = newData?.ToList().Count > 0;
        return GetFoundResponse(newData, isSuccess);
    }

    private static OMSResponse GetFoundResponse<T>(List<T>? newData, bool isSuccess)
    {
        int statusCode = isSuccess ? ApiStatusConstants.OK : ApiStatusConstants.NotFound;

        return new OMSResponse
        {
            Status = isSuccess,
            ResponseCode = statusCode,
            ResponseMessage = isSuccess ? "Record(s) Found" : "No record(s) found",
            ResponseData = newData,
        };
    }

    public static OMSResponse GetDownloadResponse(object data)
    {
        bool success = data != null;
        int statusCode = success ? ApiStatusConstants.OK : ApiStatusConstants.NoContent;

        return new OMSResponse
        {
            Status = success,
            ResponseCode = statusCode,
            ResponseMessage = success ? "File downloaded successfully" : "Failure downloading file",
            ResponseData = data,
        };
    }

    public static OMSResponse CreateResponse(SpResponse spResponse)
    {
        int statusCode = spResponse.Success ? ApiStatusConstants.Created : ApiStatusConstants.UnprocessableEntity;
        if (!(new int[] { 0, 1 }.Contains(spResponse.Code)))
        {
            statusCode = spResponse.Code;
        }
        return GetAddUpdateDeleteResponse(spResponse, statusCode);
    }

    public static OMSResponse UpdateResponse(SpResponse spResponse)
    {
        return GetOperationResponse(spResponse);
    }

    public static OMSResponse DeleteResponse(SpResponse spResponse)
    {
        return GetOperationResponse(spResponse);
    }

    private static OMSResponse GetAddUpdateDeleteResponse(SpResponse spResponse, int statusCode)
    {
        return new OMSResponse
        {
            Status = spResponse.Success,
            ResponseCode = statusCode,
            ResponseMessage = spResponse.Message,
            ResponseData = spResponse.Data,
        };
    }
    private static OMSResponse GetOperationResponse(SpResponse spResponse)
    {
        int statusCode = spResponse.Success ? ApiStatusConstants.OK : ApiStatusConstants.UnprocessableEntity;
        if (!(new int[] { 0, 1 }.Contains(spResponse.Code)))
        {
            statusCode = spResponse.Code;
        }
        return GetAddUpdateDeleteResponse(spResponse, statusCode);
    }
}

