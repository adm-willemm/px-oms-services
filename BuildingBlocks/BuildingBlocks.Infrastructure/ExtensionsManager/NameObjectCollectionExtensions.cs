using System.Collections.Specialized;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class NameObjectCollectionExtensions
{
    public static IEnumerable<TElement> Flatten<TCollection, TElement>(this TCollection collection, Func<TCollection, int, TElement> elementRetriever)
        where TCollection : NameObjectCollectionBase
    {
        for (var i = 0; i < collection.Count; i += 1)
        {
            yield return elementRetriever(collection, i);
        }
    }
}
