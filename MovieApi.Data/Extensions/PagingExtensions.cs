using Microsoft.EntityFrameworkCore;
using MovieApi.Core.Common;
namespace MovieApi.Data.Extensions;
internal static class PagingExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(this IOrderedQueryable<T> query, PagingQuery paging)
    {
        var total = await query.CountAsync();
        var offset = ((long)paging.Page - 1) * paging.PageSize;
        // A page outside the result set is empty; avoid overflowing SQL Skip's int argument.
        var items = offset >= total ? new List<T>() : await query.Skip((int)offset).Take(paging.PageSize).ToListAsync();
        return new PagedResult<T> { Items = items, TotalItems = total, CurrentPage = paging.Page, PageSize = paging.PageSize };
    }
}