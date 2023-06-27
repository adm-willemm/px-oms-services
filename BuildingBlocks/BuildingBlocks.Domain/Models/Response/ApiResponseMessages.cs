namespace BuildingBlocks.Domain.Models.Response
{
    public static class ApiResponseMessages
    {
        public static Dictionary<int, string> DefaultMessages { get; } = new Dictionary<int, string>
    {
        { 200, "Success" },
        { 201, "Created" },
        { 204, "No Content" },
        { 400, "Bad Request" },
        { 401, "Unauthorized" },
        { 403, "Forbidden" },
        { 404, "Not Found" },
        { 500, "Internal Server Error" },
        // ... add more default messages as needed
    };

        public static Dictionary<int, string> CustomMessages { get; } = new Dictionary<int, string>
    {
        { 1001, "Custom Message 1" },
        { 1002, "Custom Message 2" },
        { 1003, "Custom Message 3" },
        // ... add more custom messages as needed
    };

        public static string GetDefaultMessage(int statusCode)
        {
            return DefaultMessages.ContainsKey(statusCode) ? DefaultMessages[statusCode] : "Unknown Status";
        }

        public static string GetCustomMessage(int statusCode)
        {
            return CustomMessages.ContainsKey(statusCode) ? CustomMessages[statusCode] : "Custom Message Not Found";
        }
    }


}
