namespace OMS.WMS.WareHouse.Service;

public static class CustomResponseMessages
{
    public static string NotCreated(string actor) => $"We Could Not Create The {actor} At This Time. Please Try Again Later.";
    public static string NotFound(string actor) => $"{actor} Not Found";
    public static string NotDeleted(string actor) => $"We Could Not Delete The {actor} At This Time. Please Try Again Later.";
    public static string AlreadyExists(string actor) => $"{actor} Already Exists";
    public static string NotUpdated(string actor) => $"We Could Not Update The {actor} At This Time. Please Try Again Later.";
}