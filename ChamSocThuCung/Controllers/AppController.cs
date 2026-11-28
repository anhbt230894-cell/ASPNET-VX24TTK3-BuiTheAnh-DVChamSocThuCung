using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Controllers;

public abstract class AppController : Controller
{
    protected int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected void Notify(string message, bool error = false) => TempData[error ? "Loi" : "ThanhCong"] = message;

    protected void NotifyResult(string? error, string success) => Notify(error ?? success, error is not null);
}
