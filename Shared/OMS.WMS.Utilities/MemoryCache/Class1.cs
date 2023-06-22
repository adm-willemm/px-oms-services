//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Caching.Memory;

//namespace OMS.WMS.Utilities.MemoryCache;

//public class CacheMiddleware
//{
//    private readonly RequestDelegate _next;
//    private readonly MemoryCache _cache;

//    public CacheMiddleware(RequestDelegate next)
//    {
//        _next = next;
//        _cache = new MemoryCache(new MemoryCacheOptions());
//    }

//    public async Task InvokeAsync(HttpContext context)
//    {
//        var cacheKey = GenerateCacheKey(context.Request);
//        var cachedResponse = _cache.Get(cacheKey) as CachedResponse;

//        if (cachedResponse != null)
//        {
//            context.Response.StatusCode = (int)cachedResponse.StatusCode;
//            context.Response.ContentType = cachedResponse.ContentType;

//            await context.Response.WriteAsync(cachedResponse.Content);
//            return;
//        }

//        var originalBodyStream = context.Response.Body;
//        using var responseBody = new MemoryStream();
//        context.Response.Body = responseBody;

//        await _next(context);

//        responseBody.Seek(0, SeekOrigin.Begin);
//        var response = await new StreamReader(responseBody).ReadToEndAsync();

//        var cacheEntryOptions = new MemoryCacheEntryOptions()
//            .SetAbsoluteExpiration(TimeSpan.FromSeconds(10));

//        _cache.Set(cacheKey, new CachedResponse
//        {
//            StatusCode = context.Response.StatusCode,
//            ContentType = context.Response.ContentType,
//            Content = response
//        }, cacheEntryOptions);

//        responseBody.Seek(0, SeekOrigin.Begin);
//        await responseBody.CopyToAsync(originalBodyStream);
//    }

//    private string GenerateCacheKey(HttpRequest request)
//    {
//        var keyBuilder = new StringBuilder();
//        keyBuilder.Append($"{request.Path}");

//        foreach (var query in request.Query)
//        {
//            keyBuilder.Append($"{query.Key}-{query.Value}");
//        }

//        return keyBuilder.ToString();
//    }
//}

//private class CachedResponse
//{
//    public int StatusCode { get; set; }
//    public string ContentType { get; set; }
//    public string Content { get; set; }
//}
