namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class DictionaryExtensions
{
    /// <summary>
    /// Retrieves the enum value associated with the specified key from the dictionary.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="instance">The dictionary instance.</param>
    /// <param name="key">The key.</param>
    /// <returns>The enum value associated with the key.</returns>
    /// <exception cref="ArgumentException">Thrown when TEnum is not an enumerated type.</exception>
    public static TEnum GetEnum<TEnum>(this IDictionary<string, object> instance, string key) where TEnum : struct, Enum
    {
        TEnum value = default;
        if (!typeof(TEnum).IsEnum)
        {
            throw new ArgumentException("TEnum must be an enumerated type");
        }
        else
        {
            if (instance.TryGetValue(key, out object? temp))
            {
                value = temp.ToString().ToEnum<TEnum>(default);
            }
        }
        return value;
    }

    /// <summary>
    /// Retrieves the value associated with the specified key from the dictionary, or returns the specified default value if the key is not found.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="instance">The dictionary instance.</param>
    /// <param name="key">The key.</param>
    /// <param name="defaultValue">The default value to return if the key is not found.</param>
    /// <returns>The value associated with the key, or the default value if the key is not found.</returns>
    public static T GetOrDefault<T>(this IDictionary<string, T> instance, string key, T defaultValue)
    {
        if (instance.TryGetValue(key, out T? value))
        {
            return value;
        }
        return defaultValue;
    }

    /// <summary>
    /// Retrieves the value associated with the specified key from the dictionary, or returns the default value for the value type if the key is not found.
    /// </summary>
    /// <typeparam name="K">The type of the key.</typeparam>
    /// <typeparam name="V">The type of the value.</typeparam>
    /// <param name="instance">The dictionary instance.</param>
    /// <param name="key">The key.</param>
    /// <returns>The value associated with the key, or the default value for the value type if the key is not found.</returns>
    public static V? GetOrDefault<K, V>(this IDictionary<K, V> instance, K key)
    {
        if (instance.TryGetValue(key, out V? value))
        {
            return value;
        }
        return default;
    }

    /// <summary>
    /// Retrieves and removes the value associated with the specified key from the dictionary, or returns the specified default value if the key is not found.
    /// </summary>
    /// <param name="instance">The dictionary instance.</param>
    /// <param name="key">The key.</param>
    /// <param name="defaultValue">The default value to return if the key is not found.</param>
    /// <returns>The value associated with the key, or the default value if the key is not found.</returns>
    public static string? GetAndRemoveOrDefault(this IDictionary<string, object> instance, string key, string defaultValue)
    {
        if (instance.TryGetValue(key, out object? value) && value.IsNotNull())
        {
            instance.Remove(key);
            return value.ToString();
        }
        return defaultValue;
    }

    /// <summary>
    /// Adds an item to the collection associated with the specified key in the dictionary.
    /// If the key does not exist in the dictionary, a new collection will be created.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <typeparam name="TValue">The type of the value (collection).</typeparam>
    /// <typeparam name="TCollectionItem">The type of the items in the collection.</typeparam>
    /// <param name="dictionary">The dictionary instance.</param>
    /// <param name="key">The key.</param>
    /// <param name="item">The item to add to the collection.</param>
    /// <remarks>The value associated with the key must be a collection type.</remarks>
    public static void AddToList<TKey, TValue, TCollectionItem>(this IDictionary<TKey, TValue> dictionary, TKey key, TCollectionItem item)
        where TValue : class, ICollection<TCollectionItem>, new()
    {
        var collection = dictionary.GetOrDefault(key) ?? new TValue();
        collection.Add(item);
        dictionary[key] = collection;
    }

    /// <summary>
    /// Adds multiple items to the collection associated with the specified key in the dictionary.
    /// If the key does not exist in the dictionary, a new collection will be created.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <typeparam name="TValue">The type of the value (collection).</typeparam>
    /// <typeparam name="TCollectionItem">The type of the items in the collection.</typeparam>
    /// <param name="dictionary">The dictionary instance.</param>
    /// <param name="key">The key.</param>
    /// <param name="items">The items to add to the collection.</param>
    /// <remarks>The value associated with the key must be a collection type.</remarks>
    public static void AddToList<TKey, TValue, TCollectionItem>(this IDictionary<TKey, TValue> dictionary, TKey key, ICollection<TCollectionItem> items)
        where TValue : class, ICollection<TCollectionItem>, new()
    {
        var collection = dictionary.GetOrDefault(key) ?? new TValue();
        foreach (var item in items)
        {
            collection.Add(item);
        }
        dictionary[key] = collection;
    }

    /// <summary>
    /// Checks if the dictionary is not null or empty.
    /// </summary>
    /// <typeparam name="K">The type of the key.</typeparam>
    /// <typeparam name="V">The type of the value.</typeparam>
    /// <param name="dictionary">The dictionary instance.</param>
    /// <returns>True if the dictionary is not null or empty; otherwise, false.</returns>
    public static bool IsNotNullOrEmpty<K, V>(this Dictionary<K, V> dictionary)
    {
        return dictionary.IsNotNull() && dictionary.Count > 0;
    }

    /// <summary>
    /// Merges the values from the second dictionary into the first dictionary.
    /// If a key already exists in the first dictionary, the value from the second dictionary will not be added.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="first">The first dictionary.</param>
    /// <param name="second">The second dictionary.</param>
    public static void Merge<TKey, TValue>(this IDictionary<TKey, TValue> first, IDictionary<TKey, TValue> second)
    {
        if (second.IsNull())
        {
            return;
        }
        if (first.IsNull())
        {
            first = new Dictionary<TKey, TValue>();
        }

        foreach (var item in second)
        {
            if (!first.ContainsKey(item.Key))
            {
                first.Add(item.Key, item.Value);
            }
        }
    }

    /// <summary>
    /// Creates a new dictionary with the same key-value pairs as the original dictionary.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="dictionary">The dictionary to clone.</param>
    /// <returns>A new dictionary with the same key-value pairs as the original dictionary.</returns>
    public static IDictionary<TKey, TValue> Clone<TKey, TValue>(this IDictionary<TKey, TValue> dictionary)
    {
        return dictionary == null ? new Dictionary<TKey, TValue>() : new Dictionary<TKey, TValue>(dictionary);
    }

    /// <summary>
    /// Merges the values from the second dictionary into the first dictionary and returns the updated dictionary.
    /// If a key already exists in the first dictionary, the value from the second dictionary will not be added.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="first">The first dictionary.</param>
    /// <param name="second">The second dictionary.</param>
    /// <returns>The merged dictionary with values from both dictionaries.</returns>
    public static IDictionary<TKey, TValue> MergeAndReturn<TKey, TValue>(this IDictionary<TKey, TValue> first, IDictionary<TKey, TValue> second)
    {
        first.Merge(second);
        return first;
    }

    /// <summary>
    /// Removes all key-value pairs from the dictionary that satisfy the specified condition.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="dictionary">The dictionary instance.</param>
    /// <param name="predicate">The condition to check for each value.</param>
    public static void RemoveAll<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, Func<TValue, bool> predicate)
    {
        var keys = dictionary.Keys.Where(k => predicate(dictionary[k])).ToList();
        foreach (var key in keys)
        {
            dictionary.Remove(key);
        }
    }

    /// <summary>
    /// Deconstructs a key-value pair into separate variables.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="keyValuePair">The key-value pair to deconstruct.</param>
    /// <param name="key">The deconstructed key.</param>
    /// <param name="value">The deconstructed value.</param>
    public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> keyValuePair, out TKey key, out TValue value)
    {
        key = keyValuePair.Key;
        value = keyValuePair.Value;
    }


    /// <summary>
    /// Copies the values from one dictionary to another dictionary, excluding specified keys.
    /// </summary>
    /// <param name="toObject">The dictionary to copy to.</param>
    /// <param name="fromObject">The dictionary to copy from.</param>
    /// <param name="keysToExcludeFromLoadPreviousNote">The dictionary that contains keys to exclude.</param>
    public static void CopyValuesFrom(this Dictionary<string, object> toObject, Dictionary<string, object> fromObject, Dictionary<string, string> keysToExcludeFromLoadPreviousNote)
    {
        foreach (var (key, _) in fromObject)
        {
            if (keysToExcludeFromLoadPreviousNote.ContainsKey(key.ToLower()) || key.ToLower().Contains("vitalsignlist") || key.ToLower().Contains("coordinationofcare") || key.ToLower().Contains("flacc"))
            {
                if (!key.ToLower().Contains("visit") && !key.ToLower().Contains("physician"))
                {
                    var value = fromObject.GetOrDefault(key);
                    if (value != null && value.GetType().IsArray)
                    {
                        toObject[key] = new string[0];
                    }
                    else
                    {
                        toObject[key] = string.Empty;
                    }
                }
                continue;
            }

            if (toObject.Any(toProperty => key == toProperty.Key))
            {
                toObject[key] = fromObject.GetOrDefault(key);
            }
        }
    }
}



