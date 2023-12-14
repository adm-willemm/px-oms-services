using System.Linq.Expressions;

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
        //public static bool Any<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        //{
        //    return source.Any(predicate);
        //}

        // Method 8: None for checking if no item in the list satisfies a condition
        public static bool None<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            return !source.Any(predicate);
        }

        public static Expression<Func<T, bool>> True<T>() { return f => true; }
        public static Expression<Func<T, bool>> False<T>() { return f => false; }

        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
            return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(expr1.Body, invokedExpr), expr1.Parameters);
        }

        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
            return Expression.Lambda<Func<T, bool>>(Expression.OrElse(expr1.Body, invokedExpr), expr1.Parameters);
        }
    }

}
