using System.Linq.Expressions;
using ChamSocThuCung.Data;
using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Services;

public class CatalogService(ChamSocThuCungDbContext db)
{
    internal static readonly Expression<Func<DichVu, ServiceItem>> Project =
        x => new ServiceItem(x.MaDichVu, x.TenDichVu, x.LoaiDichVu, x.MoTa, x.Gia, x.ThoiLuongPhut, x.HinhAnh, x.HoatDong);

    public async Task<IReadOnlyList<ServiceItem>> FeaturedAsync() => await db.DichVu.AsNoTracking().Where(x => x.HoatDong)
        .OrderBy(x => x.MaDichVu).Take(3).Select(Project).ToListAsync();

    public async Task<CatalogVM> ListAsync(string? search, string? category, int page, bool includeInactive = false)
    {
        var query = db.DichVu.AsNoTracking();
        if (!includeInactive)
            query = query.Where(x => x.HoatDong);
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x => x.TenDichVu.Contains(search) || x.MoTa!.Contains(search));
        }
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(x => x.LoaiDichVu == category);

        return new(await query.OrderBy(x => x.MaDichVu).Select(Project).PageAsync(page), search, category);
    }

    public Task<ServiceItem?> GetAsync(int id) => db.DichVu.AsNoTracking().Where(x => x.MaDichVu == id && x.HoatDong)
        .Select(Project).SingleOrDefaultAsync();

    public Task<ServiceEditVM?> GetEditAsync(int id) => db.DichVu.AsNoTracking().Where(x => x.MaDichVu == id)
        .Select(x => new ServiceEditVM { Name = x.TenDichVu, Category = x.LoaiDichVu, Description = x.MoTa,
            Price = x.Gia, Duration = x.ThoiLuongPhut, Image = x.HinhAnh }).SingleOrDefaultAsync();

    public async Task<bool> SaveAsync(int? id, ServiceEditVM model)
    {
        var service = id.HasValue ? await db.DichVu.FindAsync(id.Value) : new DichVu();
        if (service is null)
            return false;

        service.TenDichVu = model.Name.Trim();
        service.LoaiDichVu = model.Category;
        service.MoTa = model.Description?.Trim();
        service.Gia = model.Price!.Value;
        service.ThoiLuongPhut = model.Duration!.Value;
        if (model.Image is not null)
            service.HinhAnh = model.Image;
        if (!id.HasValue)
            db.DichVu.Add(service);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetActiveAsync(int id, bool active) =>
        await db.DichVu.Where(x => x.MaDichVu == id).ExecuteUpdateAsync(x => x.SetProperty(s => s.HoatDong, active)) == 1;
}
