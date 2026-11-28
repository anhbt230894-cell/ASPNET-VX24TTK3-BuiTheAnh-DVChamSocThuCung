using System.Data;
using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using ChamSocThuCung.Data;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Services;

public interface IAuthService
{
    Task<bool> RegisterAsync(RegisterVM model);
    Task<(ClaimsPrincipal? Principal, string? Error)> LoginAsync(LoginVM model);
    Task<ClaimsPrincipal?> ValidateSessionAsync(ClaimsPrincipal principal);
    Task<ProfileVM> GetProfileAsync(int id);
    Task<bool> UpdateProfileAsync(int id, ProfileVM model);
    Task<string?> CreateResetTokenAsync(ForgotPasswordVM model);
    Task<bool> CanResetAsync(string? token);
    Task<bool> ResetPasswordAsync(string? token, string password);
    Task<string?> ChangePasswordAsync(int id, ChangePasswordVM model);
    Task<PagedList<CustomerItem>> CustomersAsync(string? search, int page);
    Task<bool> SetCustomerActiveAsync(int id, bool active);
    Task<(string Email, string Password)?> SetTemporaryPasswordAsync(int id);
}

public class AuthService(ChamSocThuCungDbContext db, TimeProvider clock) : IAuthService
{
    private const string SessionStamp = "phien-xac-thuc";
    private const string SessionVersion = "phien-ban-xac-thuc";

    public async Task<bool> RegisterAsync(RegisterVM model)
    {
        var email = NormalizeEmail(model.Email);
        if (await db.NguoiDung.AnyAsync(x => x.Email == email))
            return false;

        db.NguoiDung.Add(new NguoiDung
        {
            MaVaiTro = await db.VaiTro.Where(x => x.TenVaiTro == Roles.Customer).Select(x => x.MaVaiTro).SingleAsync(),
            HoTen = model.Name.Trim(), Email = email, SoDienThoai = model.Phone, MatKhauHash = PasswordHelper.Hash(model.Password)
        });
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException exception) when (SqlErrors.IsDuplicate(exception)) { return false; }
        return true;
    }

    public async Task<(ClaimsPrincipal? Principal, string? Error)> LoginAsync(LoginVM model)
    {
        var email = NormalizeEmail(model.Email);
        var user = await db.NguoiDung.AsNoTracking().Include(x => x.VaiTro).SingleOrDefaultAsync(x => x.Email == email);
        if (user is null || !PasswordHelper.Verify(model.Password, user.MatKhauHash))
            return (null, "Email hoặc mật khẩu không đúng.");

        return user.HoatDong ? (Principal(user), null) : (null, "Tài khoản của bạn đang bị khóa.");
    }

    public async Task<ClaimsPrincipal?> ValidateSessionAsync(ClaimsPrincipal principal)
    {
        if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return null;

        var user = await db.NguoiDung.AsNoTracking().Include(x => x.VaiTro)
            .SingleOrDefaultAsync(x => x.MaNguoiDung == id && x.HoatDong);
        var version = principal.FindFirstValue(SessionVersion) ?? "0";
        return user is not null && version == SessionVersionValue(user)
            && principal.FindFirstValue(SessionStamp) == PasswordHelper.Fingerprint(user.MatKhauHash)
            ? Principal(user) : null;
    }

    public Task<ProfileVM> GetProfileAsync(int id) => db.NguoiDung.AsNoTracking().Where(x => x.MaNguoiDung == id)
        .Select(x => new ProfileVM { Name = x.HoTen, Email = x.Email, Phone = x.SoDienThoai, Address = x.DiaChi }).SingleAsync();

    public async Task<bool> UpdateProfileAsync(int id, ProfileVM model)
    {
        var user = await db.NguoiDung.SingleAsync(x => x.MaNguoiDung == id);
        if (!user.HoatDong)
            return false;

        user.HoTen = model.Name.Trim();
        user.SoDienThoai = model.Phone;
        user.DiaChi = model.Address?.Trim();
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return false; }
        return true;
    }

    public async Task<string?> CreateResetTokenAsync(ForgotPasswordVM model)
    {
        var email = NormalizeEmail(model.Email);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var id = await db.NguoiDung.Where(x => x.Email == email && x.SoDienThoai == model.Phone && x.HoatDong && x.VaiTro.TenVaiTro == Roles.Customer)
                .Select(x => (int?)x.MaNguoiDung).SingleOrDefaultAsync();
            if (id is null)
                return null;

            await InvalidateTokensAsync(id.Value);
            var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
            db.TokenDatLaiMatKhau.Add(new TokenDatLaiMatKhau
            {
                MaNguoiDung = id.Value, Token = PasswordHelper.Fingerprint(token), HetHanLuc = clock.GetUtcNow().UtcDateTime.AddMinutes(10)
            });
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return token;
        }
        catch (Exception exception) when (SqlErrors.IsConflict(exception)) { return null; }
    }

    public Task<bool> CanResetAsync(string? token) =>
        IsTokenShape(token) ? ValidTokens(token!).AnyAsync() : Task.FromResult(false);

    public async Task<bool> ResetPasswordAsync(string? token, string password)
    {
        if (!IsTokenShape(token))
            return false;

        var hash = PasswordHelper.Hash(password);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var reset = await ValidTokens(token!).Include(x => x.NguoiDung).SingleOrDefaultAsync();
            if (reset is null)
                return false;

            reset.NguoiDung.MatKhauHash = hash;
            await InvalidateTokensAsync(reset.MaNguoiDung);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch (Exception exception) when (SqlErrors.IsConflict(exception)) { return false; }
    }

    public async Task<string?> ChangePasswordAsync(int id, ChangePasswordVM model)
    {
        var user = await db.NguoiDung.SingleOrDefaultAsync(x => x.MaNguoiDung == id && x.HoatDong);
        if (user is null || !PasswordHelper.Verify(model.OldPassword, user.MatKhauHash))
            return "Mật khẩu hiện tại không đúng.";

        user.MatKhauHash = PasswordHelper.Hash(model.Password);
        return await SavePasswordAsync(user) ? null : "Tài khoản vừa được cập nhật. Vui lòng thử lại.";
    }

    public Task<PagedList<CustomerItem>> CustomersAsync(string? search, int page)
    {
        var query = db.NguoiDung.AsNoTracking().Where(x => x.VaiTro.TenVaiTro == Roles.Customer);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.HoTen.Contains(term) || x.Email.Contains(term) || x.SoDienThoai.Contains(term));
        }
        return query.OrderByDescending(x => x.MaNguoiDung)
            .Select(x => new CustomerItem(x.MaNguoiDung, x.HoTen, x.Email, x.SoDienThoai, x.HoatDong)).PageAsync(page);
    }

    public async Task<bool> SetCustomerActiveAsync(int id, bool active)
    {
        var user = await db.NguoiDung.SingleOrDefaultAsync(x => x.MaNguoiDung == id && x.VaiTro.TenVaiTro == Roles.Customer);
        if (user is null)
            return false;

        if (!active && user.HoatDong)
            user.PhienBanXacThuc++;
        user.HoatDong = active;
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            await db.SaveChangesAsync();
            if (!active)
                await InvalidateTokensAsync(id);
            await transaction.CommitAsync();
            return true;
        }
        catch (Exception exception) when (SqlErrors.IsConflict(exception)) { return false; }
    }

    public async Task<(string Email, string Password)?> SetTemporaryPasswordAsync(int id)
    {
        var user = await db.NguoiDung.SingleOrDefaultAsync(x => x.MaNguoiDung == id && x.VaiTro.TenVaiTro == Roles.Customer);
        if (user is null)
            return null;

        var password = "Pet1-" + WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(12));
        user.MatKhauHash = PasswordHelper.Hash(password);
        return await SavePasswordAsync(user) ? (user.Email, password) : null;
    }

    private async Task<bool> SavePasswordAsync(NguoiDung user)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            await db.SaveChangesAsync();
            await InvalidateTokensAsync(user.MaNguoiDung);
            await transaction.CommitAsync();
            return true;
        }
        catch (Exception exception) when (SqlErrors.IsConflict(exception)) { return false; }
    }

    private IQueryable<TokenDatLaiMatKhau> ValidTokens(string token)
    {
        var digest = PasswordHelper.Fingerprint(token);
        var now = clock.GetUtcNow().UtcDateTime;
        return db.TokenDatLaiMatKhau.Where(x => x.Token == digest && !x.DaSuDung && x.HetHanLuc > now
            && x.NguoiDung.HoatDong && x.NguoiDung.VaiTro.TenVaiTro == Roles.Customer);
    }

    private Task<int> InvalidateTokensAsync(int id) => db.TokenDatLaiMatKhau.Where(x => x.MaNguoiDung == id && !x.DaSuDung)
        .ExecuteUpdateAsync(x => x.SetProperty(t => t.DaSuDung, true));

    private static bool IsTokenShape(string? token) => token is { Length: 43 };
    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string SessionVersionValue(NguoiDung user) => user.PhienBanXacThuc.ToString(CultureInfo.InvariantCulture);

    private static ClaimsPrincipal Principal(NguoiDung user) => new(new ClaimsIdentity(
        [new(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()), new(ClaimTypes.Name, user.HoTen),
         new(ClaimTypes.Role, user.VaiTro.TenVaiTro), new(SessionStamp, PasswordHelper.Fingerprint(user.MatKhauHash)),
         new(SessionVersion, SessionVersionValue(user))],
        CookieAuthenticationDefaults.AuthenticationScheme));
}
