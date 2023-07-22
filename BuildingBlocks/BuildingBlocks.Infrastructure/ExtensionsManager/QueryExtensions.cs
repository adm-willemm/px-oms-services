namespace BuildingBlocks.Infrastructure.ExtensionsManager
{
    public static class QueryExtensions
    {
        // Method 1: FilterBy for Lists
        public static List<T> FilterToList<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            return source.Where(predicate).ToList(); 
        }

        // Method 2: FindBy for Single Records 
        public static T? FilterToOne<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            if (source.IsNotNullOrEmpty())
            {
                return source.FirstOrDefault(predicate);
            }
            return default;
        }

        // Method 3: MapTo for Mapping single records to a new type
        public static TDest MapTo<TSource, TDest>(this TSource source, Func<TSource, TDest> mapper)
        {
            return mapper(source);
        }

        // Method 4: MapList for Mapping lists to a new type
        public static List<TDest> MapList<TSource, TDest>(this IEnumerable<TSource> source, Func<TSource, TDest> mapper)
        {
            return source.Select(mapper).ToList();
        }

        // Method 6: DistinctBy for filtering distinct items based on a key selector
        public static IEnumerable<T> DistinctBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector)
        {
            return source.GroupBy(keySelector).Select(grp => grp.First());
        }

        // Method 7: Any for checking if any item in the list satisfies a condition
        public static bool Any<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            return source.Any(predicate);
        }

        // Method 8: None for checking if no item in the list satisfies a condition
        public static bool None<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            return !source.Any(predicate);
        }

    }

}
