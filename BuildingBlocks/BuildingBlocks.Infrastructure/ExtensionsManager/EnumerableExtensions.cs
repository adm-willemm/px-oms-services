using System.Diagnostics;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class EnumerableExtensions
{
    #region ForEach

    /// <summary>
    /// Performs the specified action on each element of the IEnumerable.
    /// </summary>
    /// <typeparam name="T">The type of elements in the IEnumerable.</typeparam>
    /// <param name="enumerable">The IEnumerable to iterate over.</param>
    /// <param name="action">The action to perform on each element.</param>
    [DebuggerStepThrough]
    public static void ForEach<T>(this IEnumerable<T> enumerable, Action<T> action)
    {
        foreach (T item in enumerable)
        {
            action(item);
        }
    }

    /// <summary>
    /// Performs the specified action on each key-value pair in the IDictionary.
    /// </summary>
    /// <typeparam name="K">The type of keys in the IDictionary.</typeparam>
    /// <typeparam name="V">The type of values in the IDictionary.</typeparam>
    /// <param name="dictionary">The IDictionary to iterate over.</param>
    /// <param name="action">The action to perform on each key-value pair.</param>
    [DebuggerStepThrough]
    public static void ForEach<K, V>(this IDictionary<K, V> dictionary, Action<K, V> action)
    {
        foreach (KeyValuePair<K, V> item in dictionary)
        {
            action(item.Key, item.Value);
        }
    }

    #endregion

    #region ToCommaSeparatedList

    /// <summary>
    /// Converts the IEnumerable to a comma-separated list of string representations of the elements, with each element enclosed in single quotes.
    /// </summary>
    /// <typeparam name="T">The type of elements in the IEnumerable.</typeparam>
    /// <param name="enumerable">The IEnumerable to convert.</param>
    /// <returns>A comma-separated list of string representations of the elements.</returns>
    [DebuggerStepThrough]
    public static string ToCommaSeparatedList<T>(this IEnumerable<T> enumerable)
    {
        return string.Join(",", enumerable.Select(s => string.Concat("'", s, "'")));
    }

    /// <summary>
    /// Converts the IEnumerable to a comma-separated list of string representations of the elements without enclosing quotes.
    /// </summary>
    /// <typeparam name="T">The type of elements in the IEnumerable.</typeparam>
    /// <param name="enumerable">The IEnumerable to convert.</param>
    /// <returns>A comma-separated list of string representations of the elements.</returns>
    [DebuggerStepThrough]
    public static string ToCommaSeparatedNoQuote<T>(this IEnumerable<T> enumerable)
    {
        return enumerable.Join(",");
    }

    /// <summary>
    /// Converts the IEnumerable to a comma and space-separated list of string representations of the elements.
    /// </summary>
    /// <typeparam name="T">The type of elements in the IEnumerable.</typeparam>
    /// <param name="enumerable">The IEnumerable to convert.</param>
    /// <returns>A comma and space-separated list of string representations of the elements.</returns>
    [DebuggerStepThrough]
    public static string ToCommaSpaceSeparatedList<T>(this IEnumerable<T> enumerable)
    {
        return enumerable.Join(", ");
    }

    /// <summary>
    /// Converts the IEnumerable of DateTime objects to a comma and space-separated list of formatted date strings.
    /// </summary>
    /// <param name="enumerable">The IEnumerable of DateTime objects to convert.</param>
    /// <returns>A comma and space-separated list of formatted date strings.</returns>
    [DebuggerStepThrough]
    public static string ToCommaSpaceSeparatedList(this IEnumerable<DateTime> enumerable)
    {
        return enumerable.Select(date => date.ToDateFormat()).ToCommaSpaceSeparatedList();
    }

    #endregion

    #region ToHashSet

    /// <summary>
    /// Converts the IEnumerable to a HashSet.
    /// </summary>
    /// <typeparam name="T">The type of elements in the IEnumerable.</typeparam>
    /// <param name="list">The IEnumerable to convert.</param>
    /// <returns>A HashSet containing the elements of the IEnumerable.</returns>
    public static HashSet<T> ToHashSet<T>(this IEnumerable<T> list)
    {
        var set = new HashSet<T>();
        foreach (var item in list)
        {
            set.Add(item);
        }
        return set;
    }

    #endregion

    #region IsNotNullOrEmpty

    /// <summary>
    /// Checks whether the IList is not null or empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the IList.</typeparam>
    /// <param name="list">The IList to check.</param>
    /// <returns>True if the IList is not null or empty; otherwise, false.</returns>
    [DebuggerStepThrough]
    public static bool IsNotNullOrEmpty<T>(this IList<T> list)
    {
        return list != null && list.Count > 0;
    }

    /// <summary>
    /// Checks whether the IList is null or empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the IList.</typeparam>
    /// <param name="list">The IList to check.</param>
    /// <returns>True if the IList is null or empty; otherwise, false.</returns>
    [DebuggerStepThrough]
    public static bool IsNullOrEmpty<T>(this IList<T> list)
    {
        return list == null || list.Count == 0;
    }

    /// <summary>
    /// Checks whether the IEnumerable is not null or empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the IEnumerable.</typeparam>
    /// <param name="enumerable">The IEnumerable to check.</param>
    /// <returns>True if the IEnumerable is not null or empty; otherwise, false.</returns>
    [DebuggerStepThrough]
    public static bool IsNotNullOrEmpty<T>(this IEnumerable<T> enumerable)
    {
        return enumerable != null && enumerable.Any();
    }

    /// <summary>
    /// Checks whether the IEnumerable is null or empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the IEnumerable.</typeparam>
    /// <param name="enumerable">The IEnumerable to check.</param>
    /// <returns>True if the IEnumerable is null or empty; otherwise, false.</returns>
    [DebuggerStepThrough]
    public static bool IsNullOrEmpty<T>(this IEnumerable<T> enumerable)
    {
        return enumerable == null || !enumerable.Any();
    }

    #endregion

    #region Dequeue

    /// <summary>
    /// Removes and returns a specified number of elements from the beginning of the Queue.
    /// </summary>
    /// <typeparam name="T">The type of elements in the Queue.</typeparam>
    /// <param name="queue">The Queue to remove elements from.</param>
    /// <param name="limit">The maximum number of elements to remove.</param>
    /// <returns>An IEnumerable containing the removed elements.</returns>
    [DebuggerStepThrough]
    public static IEnumerable<T> Dequeue<T>(this Queue<T> queue, int limit)
    {
        do
        {
            if (queue.Count == 0)
            {
                yield break;
            }
            yield return queue.Dequeue();
            limit--;
        } while (limit > 0);
    }

    #endregion

    #region CombineValues

    /// <summary>
    /// Combines the values in the IList by summing them up.
    /// </summary>
    /// <param name="items">The IList of integers to combine.</param>
    /// <returns>The sum of the values in the IList.</returns>
    [DebuggerStepThrough]
    public static int CombineValues(this IList<int> items)
    {
        int value = 0;
        if (items.IsNotNullOrEmpty())
        {
            items.ForEach(i => value += i);
        }
        return value;
    }

    #endregion

    #region AddColons

    /// <summary>
    /// Joins the elements of the IList into a single string separated by colons.
    /// </summary>
    /// <param name="items">The IList of strings to join.</param>
    /// <returns>A string with the elements of the IList joined by colons.</returns>
    [DebuggerStepThrough]
    public static string AddColons(this IList<string> items)
    {
        return items.Join(";");
    }

    #endregion

    #region Join

    /// <summary>
    /// Joins the elements of the IList into a single string using the specified separator.
    /// </summary>
    /// <param name="items">The IList of strings to join.</param>
    /// <param name="separator">The string used to separate the elements.</param>
    /// <returns>A string with the elements of the IList joined using the specified separator.</returns>
    [DebuggerStepThrough]
    public static string Join(this IList<string> items, string separator)
    {
        if (!items.IsNotNullOrEmpty())
            return string.Empty;

        var filteredElements = items.Where(s => s.IsNotNullOrEmpty()).Join(separator);
        return filteredElements ?? string.Empty;
    }

    #endregion

    #region PhoneEncode

    /// <summary>
    /// Joins the elements of the IList into a single string without any separator.
    /// </summary>
    /// <param name="phoneNumberElements">The IList of string elements to join.</param>
    /// <returns>A string with the elements of the IList joined without any separator.</returns>
    [DebuggerStepThrough]
    public static string PhoneEncode(this IList<string> phoneNumberElements)
    {
        return phoneNumberElements.Join("");
    }

    #endregion

    #region PhoneDecode

    /// <summary>
    /// Splits a phone number string into its constituent parts.
    /// </summary>
    /// <param name="phoneNumber">The phone number string to decode.</param>
    /// <returns>A List of string elements representing the decoded phone number.</returns>
    public static List<string> PhoneDecode(this string phoneNumber)
    {
        var phoneArray = new List<string>();

        if (phoneNumber.Length >= 3)
        {
            phoneArray.Add(phoneNumber.Substring(0, 3));
        }
        if (phoneNumber.Length >= 6)
        {
            phoneArray.Add(phoneNumber.Substring(3, 3));
        }
        if (phoneNumber.Length >= 10)
        {
            phoneArray.Add(phoneNumber.Substring(6, 4));
        }

        return phoneArray;
    }

    #endregion

    #region AddOrNew

    /// <summary>
    /// Adds an item to the List or creates a new List and adds the item to it.
    /// </summary>
    /// <typeparam name="T">The type of elements in the List.</typeparam>
    /// <param name="list">The List to add the item to.</param>
    /// <param name="itemToAdd">The item to add to the List.</param>
    [DebuggerStepThrough]
    public static void AddOrNew<T>(this List<T> list, T itemToAdd)
    {
        if (list == null)
        {
            list = new List<T> { itemToAdd };
        }
        else
        {
            list.Add(itemToAdd);
        }
    }

    #endregion

    #region DistinctBy

    /// <summary>
    /// Returns distinct elements from a sequence based on a key selector function.
    /// </summary>
    /// <typeparam name="TSource">The type of elements in the source sequence.</typeparam>
    /// <typeparam name="TKey">The type of the key used for comparison.</typeparam>
    /// <param name="source">The source sequence to remove duplicates from.</param>
    /// <param name="keySelector">A function to extract the key for comparison.</param>
    /// <returns>An IEnumerable containing the distinct elements from the source sequence.</returns>
    [DebuggerStepThrough]
    public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    {
        HashSet<TKey> knownKeys = new HashSet<TKey>();
        foreach (TSource element in source)
        {
            if (knownKeys.Add(keySelector(element)))
            {
                yield return element;
            }
        }
    }

    #endregion

    #region Batch

    /// <summary>
    /// Batches a List into smaller lists of a specified size.
    /// </summary>
    /// <typeparam name="T">The type of elements in the List.</typeparam>
    /// <param name="source">The List to batch.</param>
    /// <param name="batchSize">The maximum number of elements in each batch.</param>
    /// <returns>An IEnumerable of List&lt;T&gt; representing the batches.</returns>
    public static IEnumerable<List<T>> Batch<T>(List<T> source, int batchSize)
    {
        var numBatches = source.Count / batchSize;

        for (var i = 0; i < numBatches; i++)
        {
            yield return source.GetRange(i * batchSize, batchSize);
        }

        var leftOver = source.Count % batchSize;
        if (leftOver > 0)
        {
            yield return source.GetRange(numBatches * batchSize, leftOver);
        }
    }

    #endregion
}




