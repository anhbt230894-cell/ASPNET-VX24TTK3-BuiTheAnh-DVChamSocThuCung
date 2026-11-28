using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Areas.Admin.Controllers;

public class UserController(IAuthService auth) : AdminController
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        ViewData["Search"] = search;
        return View(await auth.CustomersAsync(search, page));
    }

    [HttpPost]
    public async Task<IActionResult> SetActive(int id, bool active)
    {
        var ok = await auth.SetCustomerActiveAsync(id, active);
        NotifyResult(ok ? null : "Không thể cập nhật tài khoản này.", active ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ResetPassword(int id)
    {
        if (await auth.SetTemporaryPasswordAsync(id) is { } credentials)
        {
            Notify("Đã cấp mật khẩu tạm.");
            return View(credentials);
        }
        Notify("Không thể cấp mật khẩu tạm cho tài khoản này.", error: true);
        return RedirectToAction(nameof(Index));
    }
}
