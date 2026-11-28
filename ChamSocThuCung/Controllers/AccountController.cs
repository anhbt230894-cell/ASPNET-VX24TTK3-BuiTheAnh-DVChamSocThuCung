using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ChamSocThuCung.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AccountController(IAuthService auth) : AppController
{
    [AllowAnonymous, GuestOnly, HttpGet]
    public IActionResult Register() => View(new RegisterVM());

    [AllowAnonymous, GuestOnly, HttpPost, EnableRateLimiting("TaiKhoan")]
    public async Task<IActionResult> Register(RegisterVM model)
    {
        if (!ModelState.IsValid)
            return View(model);
        if (!await auth.RegisterAsync(model))
        {
            ModelState.AddModelError(nameof(model.Email), "Email này đã được đăng ký.");
            return View(model);
        }
        Notify("Đăng ký thành công. Bạn có thể đăng nhập ngay.");
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous, GuestOnly, HttpGet]
    public IActionResult Login(string? returnUrl) => View(new LoginVM { ReturnUrl = returnUrl });

    [AllowAnonymous, GuestOnly, HttpPost, EnableRateLimiting("TaiKhoan")]
    public async Task<IActionResult> Login(LoginVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var (principal, error) = await auth.LoginAsync(model);
        if (principal is null)
        {
            ModelState.AddModelError("", error!);
            return View(model);
        }

        await HttpContext.SignInAsync(principal);
        Notify("Đăng nhập thành công.");
        if (principal.IsInRole(Roles.Admin))
            return RedirectToAction("Index", "Statistics", new { area = "Admin" });

        if (Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl!);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        Notify("Bạn đã đăng xuất.");
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous, GuestOnly, HttpGet]
    public IActionResult ForgotPassword() => View(new ForgotPasswordVM());

    [AllowAnonymous, GuestOnly, HttpPost, EnableRateLimiting("TaiKhoan")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var token = await auth.CreateResetTokenAsync(model);
        if (token is not null)
            return RedirectToAction(nameof(ResetPassword), new { token });

        ModelState.AddModelError("", "Không thể xác minh thông tin đã nhập. Vui lòng kiểm tra lại.");
        return View(model);
    }

    [AllowAnonymous, GuestOnly, HttpGet]
    public async Task<IActionResult> ResetPassword(string? token)
    {
        Response.Headers["Referrer-Policy"] = "no-referrer";
        return await auth.CanResetAsync(token) ? View(new ResetPasswordVM { Token = token }) : ExpiredToken();
    }

    [AllowAnonymous, GuestOnly, HttpPost, EnableRateLimiting("TaiKhoan")]
    public async Task<IActionResult> ResetPassword(ResetPasswordVM model)
    {
        Response.Headers["Referrer-Policy"] = "no-referrer";
        if (!ModelState.IsValid)
            return await auth.CanResetAsync(model.Token) ? View(model) : ExpiredToken();
        if (!await auth.ResetPasswordAsync(model.Token, model.Password))
            return ExpiredToken();

        Notify("Đặt lại mật khẩu thành công.");
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordVM());

    [HttpPost, EnableRateLimiting("TaiKhoan")]
    public async Task<IActionResult> ChangePassword(ChangePasswordVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var error = await auth.ChangePasswordAsync(UserId, model);
        if (error is not null)
        {
            ModelState.AddModelError("", error);
            return View(model);
        }

        await HttpContext.SignOutAsync();
        Notify("Đã đổi mật khẩu. Vui lòng đăng nhập lại.");
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public async Task<IActionResult> Profile() => View(await auth.GetProfileAsync(UserId));

    [HttpPost]
    public async Task<IActionResult> Profile(ProfileVM model)
    {
        model.Email = (await auth.GetProfileAsync(UserId)).Email;
        ModelState.Remove(nameof(model.Email));
        if (!ModelState.IsValid)
            return View(model);

        NotifyResult(await auth.UpdateProfileAsync(UserId, model) ? null : "Tài khoản vừa được cập nhật. Vui lòng thử lại.",
            "Đã lưu hồ sơ cá nhân.");
        return RedirectToAction(nameof(Profile));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private IActionResult ExpiredToken()
    {
        Notify("Mã đặt lại đã hết hạn hoặc không còn hiệu lực. Vui lòng yêu cầu mã mới.", error: true);
        return RedirectToAction(nameof(ForgotPassword));
    }
}
