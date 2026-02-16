using Microsoft.EntityFrameworkCore;

namespace DataLayer.Extensions
{
    public static class IQueryableExtensionMethods
    {
        public static async Task<(List<T> items, QueryPage page)> ToPaginatedQueriesAsync<T>(this IQueryable<T> query, int currentPage, int pageSize)
        {
            var items = await query
                        .Skip((currentPage - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();

            var count = await query.LongCountAsync();
            var page = new QueryPage
            {
                Count = count,
                Current = currentPage,
                Size = pageSize,
                Pages = Math.Max((int)Math.Ceiling(((double)count / pageSize)), 1)
                
            };

            return (items, page);
        }
    }
}
