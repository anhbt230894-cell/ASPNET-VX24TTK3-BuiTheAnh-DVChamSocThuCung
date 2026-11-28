using ChamSocThuCung.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ChamSocThuCung.Controllers;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class GuestOnlyAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
            return;

        context.Result = user.IsInRole(Roles.Admin)
            ? new RedirectToActionResult("Index", "Statistics", new { area = "Admin" })
            : new RedirectToActionResult("Index", "Home", new { area = "" });
    }
}
