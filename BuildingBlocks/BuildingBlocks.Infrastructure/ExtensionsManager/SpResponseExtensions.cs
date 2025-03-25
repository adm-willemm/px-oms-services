using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class SpResponseExtension
{
    public static SpResponse GetSpCreateResponse<T>(this int result, T? data = null) where T : class
    {
        return GetSpCreateResponse<T>(result > 0, data);
    }

    public static SpResponse GetSpUpdateResponse<T>(this int result) where T : class
    {
        return GetSpUpdateResponse<T>(result > 0);
    }
    public static SpResponse GetSpDeleteResponse<T>(this int result) where T : class
    {
        return GetSpDeleteResponse<T>(result > 0); 
    }

    public static SpResponse GetSpCreateResponse<T>(this bool result, T? data) where T : class
    {
        SpResponse response = new();
        if (result)
        {
            response.Success = true;
            response.Code = ApiStatusConstants.Created;
            response.Message = $"{GetClassName<T>()} Successfully Created"; 
            response.Data = data;
        }
        else
        {
            response.Message = $"Failure Creating {GetClassName<T>()}";
            response.Code = ApiStatusConstants.BadRequest;
        }
        return response; 
    }
    public static SpResponse GetSpUpdateResponse<T>(this bool result) where T : class
    {
        SpResponse response = new();
        if (result)
        {
            response.Success = true;
            response.Code = ApiStatusConstants.OK;
            response.Message = $"{GetClassName<T>()} Successfully Updated";
        }
        else
        {
            response.Message = $"Failure Updating {GetClassName<T>()}";
            response.Code = ApiStatusConstants.BadRequest;
        }
        return response; 
    }

    public static SpResponse GetSpUpdateResponse<T>(this bool result, T? data) where T : class
    {
        SpResponse response = new();
        if (result)
        {
            response.Success = true;
            response.Code = ApiStatusConstants.OK;
            response.Message = $"{GetClassName<T>()} Successfully Updated";
            response.Data = data;
        }
        else
        {
            response.Message = $"Failure Updating {GetClassName<T>()}";
            response.Code = ApiStatusConstants.BadRequest;
        }
        return response;
    }

    public static SpResponse GetSpStatusSetResponse<T>(this bool result, string newStatus) where T : class
    {
        SpResponse response = new(); 
        if (result)
        {
            response.Success = true;
            response.Code = ApiStatusConstants.OK;
            response.Message = $"{GetClassName<T>()} Status Successfully Set to {newStatus}";
        }
        else
        {
            response.Message = $"Failure Setting {GetClassName<T>()} Status to {newStatus}";
            response.Code = ApiStatusConstants.BadRequest;
        }
        return response;
    }
    
    public static SpResponse GetSpStatusSetResponse<T>(this int result, string newStatus) where T : class
    {
        SpResponse response = new(); 
        if (result > 0)
        {
            response.Success = true;
            response.Code = ApiStatusConstants.OK;
            response.Message = $"{GetClassName<T>()} Status Successfully Set to {newStatus}";
        }
        else
        {
            response.Message = $"Failure Setting {GetClassName<T>()} Status to {newStatus}";
            response.Code = ApiStatusConstants.BadRequest;
        }
        return response;
    }

    public static SpResponse GetSpDeleteResponse<T>(this bool result) where T : class
    {
        SpResponse response = new();
        if (result)
        {
            response.Success = true;
            response.Code = ApiStatusConstants.OK;
            response.Message = $"{GetClassName<T>()} Successfully Deleted";
        }
        else
        {
            response.Message = $"Failure Deleting {GetClassName<T>()}";
            response.Code = ApiStatusConstants.BadRequest;
        }
        return response;
    }

    private static string GetClassName<T>() where T : class
    {
        string fullName = typeof(T).FullName!;
        if (fullName.IsNotNullOrEmpty())
        {
            int lastDotIndex = fullName.LastIndexOf('.');
            if (lastDotIndex >= 0)
            {
                return fullName[(lastDotIndex + 1)..];
            }
        }
        return fullName!;
    }
}
