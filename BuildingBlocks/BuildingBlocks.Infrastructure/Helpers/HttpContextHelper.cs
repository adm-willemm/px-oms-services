using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Infrastructure.Helpers;

public static class HttpContextHelper
{
    private static IHttpContextAccessor? _httpContextAccessor;

    public static void Configure(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public static HttpContext Current => _httpContextAccessor?.HttpContext ?? throw new InvalidOperationException("HttpContextAccessor has not been configured.");
}


//public class HttpContextHelper
//{
//    private readonly IHttpContextAccessor _httpContextAccessor;

//    public HttpContextHelper(IHttpContextAccessor httpContextAccessor)
//    {
//        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
//    }
//    public HttpContext Current => _httpContextAccessor.HttpContext ?? throw new InvalidOperationException("HttpContextAccessor has not been configured.");
//}
