using BuildingBlocks.Domain.Enums;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class ListExtensions
{
    #region Public Methods

    /// <summary>
    /// Converts a null list to an empty list.
    /// </summary>
    /// <param name="list">The list to convert.</param>
    /// <returns>An empty list if the input list is null; otherwise, the original list.</returns>
    public static List<int> ConvertNullToEmptyList(this List<int>? list)
    {
        return list ?? new List<int>();
    }

    /// <summary>
    /// Creates a shallow copy of an array as a new array of type T.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the array.</typeparam>
    /// <param name="array">The array to copy.</param>
    /// <returns>A new array of type T containing the same elements as the input array.</returns>
    public static T[] CopyAs<T>(this Array? array)
    {
        if (array.IsNotNull())
        {
            T[] copy = new T[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                copy[i] = (T)array.GetValue(i)!;
            }
            return copy;
        }

        return Array.Empty<T>();
    }


    /// <summary>
    /// Divides a list into chunks of a specified size.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the list.</typeparam>
    /// <param name="source">The list to chunk.</param>
    /// <param name="chunkSize">The size of each chunk.</param>
    /// <returns>A list of lists, where each inner list contains elements from the original list.</returns>
    public static List<List<T>> ChunkBy<T>(this List<T> source, int chunkSize)
    {
        return source
            .Select((x, i) => new { Index = i, Value = x })
            .GroupBy(x => x.Index / chunkSize)
            .Select(x => x.Select(v => v.Value).ToList())
            .ToList();
    }

    public static List<T> SortByProperty<T, TKey>(this List<T> items, Func<T, TKey> keySelector, SortByEnum sortBy) 
    {
        return sortBy switch
        {
            SortByEnum.MostRecent => items.OrderByDescending(keySelector).ToList(),
            SortByEnum.LeastRecent => items.OrderBy(keySelector).ToList(),
            _ => items,
        };
    }

    #endregion
}
