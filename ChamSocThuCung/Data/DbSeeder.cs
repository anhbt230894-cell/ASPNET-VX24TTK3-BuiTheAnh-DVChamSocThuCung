using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Data;

public static class DbSeeder
{
    public static async Task InitializeAsync(ChamSocThuCungDbContext db, IConfiguration configuration, bool development)
    {
        await db.Database.MigrateAsync();

        var password = configuration["InitialAdmin:Password"] ?? (development ? "Admin@123" : null);
        if (string.IsNullOrEmpty(password) || await db.NguoiDung.AnyAsync(x => x.VaiTro.TenVaiTro == Roles.Admin))
            return;

        if (!new NewPasswordAttribute().IsValid(password))
            throw new InvalidOperationException("Mật khẩu quản trị khởi tạo phải có ít nhất 8 ký tự, gồm chữ và số, tối đa 72 byte.");

        var email = (configuration["InitialAdmin:Email"] ?? "admin@petcare.vn").Trim().ToLowerInvariant();
        if (await db.NguoiDung.AnyAsync(x => x.Email == email))
            throw new InvalidOperationException("Email quản trị khởi tạo đã được sử dụng.");

        db.NguoiDung.Add(new NguoiDung
        {
            MaVaiTro = await db.VaiTro.Where(x => x.TenVaiTro == Roles.Admin).Select(x => x.MaVaiTro).SingleAsync(),
            HoTen = "Quản trị viên",
            Email = email,
            SoDienThoai = configuration["InitialAdmin:Phone"] ?? "0900000000",
            MatKhauHash = PasswordHelper.Hash(password)
        });
        await db.SaveChangesAsync();
    }
}
