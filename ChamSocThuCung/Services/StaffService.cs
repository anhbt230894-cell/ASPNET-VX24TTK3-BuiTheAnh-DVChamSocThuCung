using ChamSocThuCung.Data;
using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Services;

public class StaffService(ChamSocThuCungDbContext db)
{
    public Task<PagedList<StaffItem>> ListAsync(string? search, int page)
    {
        var query = db.NhanVien.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.HoTen.Contains(term) || x.SoDienThoai.Contains(term));
        }
        return query.OrderBy(x => x.HoTen).ThenBy(x => x.MaNhanVien)
            .Select(x => new StaffItem(x.MaNhanVien, x.HoTen, x.SoDienThoai, x.HoatDong)).PageAsync(page);
    }

    public Task<StaffEditVM?> GetAsync(int id) => db.NhanVien.AsNoTracking().Where(x => x.MaNhanVien == id)
        .Select(x => new StaffEditVM { Name = x.HoTen, Phone = x.SoDienThoai }).SingleOrDefaultAsync();

    public async Task<bool> SaveAsync(int? id, StaffEditVM model)
    {
        var staff = id.HasValue ? await db.NhanVien.FindAsync(id.Value) : new NhanVien();
        if (staff is null)
            return false;

        staff.HoTen = model.Name.Trim();
        staff.SoDienThoai = model.Phone;
        if (!id.HasValue)
            db.NhanVien.Add(staff);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetActiveAsync(int id, bool active) =>
        await db.NhanVien.Where(x => x.MaNhanVien == id).ExecuteUpdateAsync(x => x.SetProperty(s => s.HoatDong, active)) == 1;
}
