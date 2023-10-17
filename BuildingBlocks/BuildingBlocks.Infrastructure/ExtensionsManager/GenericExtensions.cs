using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class GenericTypeExtensions
{
    public static string GetGenericTypeName(this Type type)
    {
        var typeName = string.Empty;

        if (type.IsGenericType)
        {
            var genericTypes = string.Join(",", type.GetGenericArguments().Select(t => t.Name).ToArray());
            typeName = $"{type.Name.Remove(type.Name.IndexOf('`'))}<{genericTypes}>";
        }
        else
        {
            typeName = type.Name;
        }

        return typeName;
    }

    public static string GetGenericTypeName(this object @object)
    {
        return @object.GetType().GetGenericTypeName();
    }

    public static T? DeserializeJson<T>(this string json)
    {
        if (json.IsNullOrEmpty())
        {
            return default;
        }
        return JsonConvert.DeserializeObject<T>(json);
    }

    public static string? SerializeJson<T>(this T json)
    {
        if (json is null)
        {
            return default;
        }
        return JsonConvert.SerializeObject(json, Formatting.None,
            new JsonSerializerSettings { 
                        NullValueHandling = NullValueHandling.Ignore,
                        ReferenceLoopHandling = ReferenceLoopHandling.Serialize
            });
    }
    public static string SerializeValueJson<T>(this T json)
    {
        return JsonConvert.SerializeObject(json, Formatting.None,
            new JsonSerializerSettings { 
                        NullValueHandling = NullValueHandling.Ignore,
                        ReferenceLoopHandling = ReferenceLoopHandling.Serialize
            });
    }

    public static T BindConfigSection<T>(this IConfiguration configuration) where T : new()
    {
        return configuration.GetSection(typeof(T).Name).BindConfigSection<T>();
    }

    public static bool IsNull<T>([NotNullWhen(false)] this T target)
    {
        return target == null;
    }

    public static bool IsNotNull<T>([NotNullWhen(true)] this T target)
    {
        return target != null;
    }

    public static bool IsSameAs<T, TKey>(this T source, T other, Func<T, TKey> propertySelector)
    {
        if (source == null && other == null)
            return true;

        if (source == null || other == null)
            return false;

        TKey sourcePropertyValue = propertySelector(source);
        TKey otherPropertyValue = propertySelector(other);

        return EqualityComparer<TKey>.Default.Equals(sourcePropertyValue, otherPropertyValue);
    }

    public static string GetGenericName<T>(this T instance)
    {
        return instance.GetType().FullName;  
    }

    public static Guid ToGuid<T>(this T value)
    {
        if (value.IsNull())
        {
            throw new ArgumentNullException(nameof(value));
        }

        // If the value is already a Guid, return it.
        if (value is Guid guidValue)
        {
            return guidValue;
        }

        // If the value is a string, try to parse it as a Guid.
        if (value is string stringValue && Guid.TryParse(stringValue, out Guid parsedGuid))
        {
            return parsedGuid;
        }

        // If the value has a ToString() method, try to parse its string representation as a Guid.
        if (value.GetType().GetMethod("ToString") != null &&
            Guid.TryParse(value.ToString(), out Guid toStringGuid))
        {
            return toStringGuid;
        }

        // If none of the above conditions are met, throw an exception.
        throw new InvalidOperationException($"Cannot convert {value.GetType()} to Guid.");
    }
}