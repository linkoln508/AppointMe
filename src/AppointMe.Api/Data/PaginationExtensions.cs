using AppointMe.Api.Models.Common;
using Microsoft.EntityFrameworkCore;

namespace AppointMe.Api.Data;

public static class PaginationExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(this IQueryable<T> query, int page, int pageSize)
    {
        // (SQL: SELECT COUNT(*))
        var totalCount = await query.CountAsync();

        // (SQL: LIMIT / OFFSET)
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}