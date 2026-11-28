using ChamSocThuCung.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Services;

internal static class QueryPaging
{
    public static async Task<PagedList<T>> PageAsync<T>(this IQueryable<T> query, int page)
    {
        const int pageSize = 10;
        var count = await query.CountAsync();
        var totalPages = count == 0 ? 1 : (count - 1) / pageSize + 1;
        page = Math.Clamp(page, 1, totalPages);
        return new(await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(), new(page, totalPages));
    }
}
