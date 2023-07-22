using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Domain.Models.Response
{
    public class PagedList<T> : List<T>
    {
        public PagedList(IEnumerable<T> items, int count, int pageNumber, int pageSize)
        {
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            PageSize = pageSize;
            TotalCount = count;
            AddRange(items);
        }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public static async Task<PagedList<T>> CreateAsync(IQueryable<T> source, int pageNumber,
            int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PagedList<T>(items, count, pageNumber, pageSize);
        }
        public static PagedList<T>? Create(IEnumerable<T> source, int pageNumber,
            int pageSize, int? totalCount = null)
        {
            int count = 0;
            List<T> items = new();
            if (source?.Count() > 0)
            {
                count = totalCount ?? source.Count();
                items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            }
            if (items.Count < 1)
            {
                return null;
            }
            return new PagedList<T>(items, count, pageNumber, pageSize);
        }
    }
}
