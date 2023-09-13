using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class SpResponseExtension
{
    public static SpResponse GetSpResponse<T>(this int result) where T : class
    {
        SpResponse response = new();
        if (result > 0)
        {
            response.Success = true;
            response.Code = ApiStatusConstants.Created;
            response.Message = $"{GetClassName<T>()} Successfully Created";
        }
        return response;
    }

    public static SpResponse GetSpResponse<T>(this bool result) where T : class
    {
        SpResponse response = new();
        if (result)
        {
            response.Success = true;
            response.Code = ApiStatusConstants.Created;
            response.Message = $"{GetClassName<T>()} Successfully Updated";
        }
        return response;
    }
    public static SpResponse GetSpUpdateResponse<T>(this bool result) where T : class
    {
        return GetResponse<T>(result);
    }    
    
    public static SpResponse GetSpDeleteResponse<T>(this bool result) where T : class
    {
        var response = GetResponse<T>(result);
        response.Message = $"{GetClassName<T>()} Successfully Deleted";
        return response;
    }

    private static SpResponse GetResponse<T>(bool result) where T : class
    {
        SpResponse response = new();
        if (result)
        {
            response.Success = true;
            response.Code = ApiStatusConstants.OK;
            response.Message = $"{GetClassName<T>()} Successfully Updated";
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
