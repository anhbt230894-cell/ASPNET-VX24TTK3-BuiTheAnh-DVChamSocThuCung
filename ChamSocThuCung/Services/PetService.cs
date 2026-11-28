using ChamSocThuCung.Data;
using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Services;

public interface IPetService
{
    Task<PagedList<PetItem>> ListAsync(int owner, int page);
    Task<PetEditVM?> GetAsync(int owner, int id);
    Task<bool> SaveAsync(int owner, int? id, PetEditVM model);
    Task<bool> DeleteAsync(int owner, int id);
}

public class PetService(ChamSocThuCungDbContext db) : IPetService
{
    public Task<PagedList<PetItem>> ListAsync(int owner, int page) => Owned(owner).AsNoTracking().OrderByDescending(x => x.MaThuCung)
        .Select(x => new PetItem(x.MaThuCung, x.TenThuCung, x.Loai, x.Giong, x.Tuoi, x.CanNang, x.GhiChu)).PageAsync(page);

    public Task<PetEditVM?> GetAsync(int owner, int id) => Owned(owner).AsNoTracking().Where(x => x.MaThuCung == id)
        .Select(x => new PetEditVM { Name = x.TenThuCung, Type = x.Loai, Breed = x.Giong, Age = x.Tuoi, Weight = x.CanNang, Notes = x.GhiChu })
        .SingleOrDefaultAsync();

    public async Task<bool> SaveAsync(int owner, int? id, PetEditVM model)
    {
        var pet = id.HasValue ? await Owned(owner).SingleOrDefaultAsync(x => x.MaThuCung == id) : new ThuCung { MaChuNuoi = owner };
        if (pet is null)
            return false;

        pet.TenThuCung = model.Name.Trim();
        pet.Loai = model.Type;
        pet.Giong = model.Breed?.Trim();
        pet.Tuoi = model.Age;
        pet.CanNang = model.Weight;
        pet.GhiChu = model.Notes?.Trim();
        if (!id.HasValue)
            db.ThuCung.Add(pet);
        await db.SaveChangesAsync();
        return true;
    }

    public Task<bool> DeleteAsync(int owner, int id) => DeleteOwnedAsync(Owned(owner).Where(x => x.MaThuCung == id));

    private static async Task<bool> DeleteOwnedAsync(IQueryable<ThuCung> pets) =>
        await pets.ExecuteUpdateAsync(x => x.SetProperty(p => p.DaXoa, true)) == 1;

    private IQueryable<ThuCung> Owned(int owner) => db.ThuCung.Where(x => x.MaChuNuoi == owner && !x.DaXoa);
}
