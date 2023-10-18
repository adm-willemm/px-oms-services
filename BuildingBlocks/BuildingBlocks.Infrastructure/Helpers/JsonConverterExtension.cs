using Newtonsoft.Json;

namespace BuildingBlocks.Infrastructure.Helpers;

public static class JsonConverterExtension
{
    public static string ReformedJson<T>(this T input)
    {
        var settings = new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };
       return JsonConvert.SerializeObject(input, Formatting.Indented, settings);
    }

    public static string ReformedJson<T>(this List<T> input)
    {
        var settings = new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };
        return JsonConvert.SerializeObject(input, Formatting.Indented, settings);
    }

    public static string ReformedJson<T>(this IEnumerable<T> input)
    {
        var settings = new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };
        return JsonConvert.SerializeObject(input, Formatting.Indented, settings);
    }

}
