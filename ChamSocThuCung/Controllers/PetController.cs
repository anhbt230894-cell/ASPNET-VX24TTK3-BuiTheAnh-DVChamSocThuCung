using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Controllers;

[Authorize(Roles = Roles.Customer)]
public class PetController(IPetService pets) : AppController
{
    public async Task<IActionResult> Index(int page = 1) => View(await pets.ListAsync(UserId, page));

    [HttpGet]
    public IActionResult Create(string? returnUrl)
    {
        ViewData["Title"] = "Thêm thú cưng";
        return View("Form", new PetEditVM { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public Task<IActionResult> Create(PetEditVM model) => SaveAsync(null, model);

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        ViewData["Title"] = "Sửa hồ sơ thú cưng";
        return await pets.GetAsync(UserId, id) is { } model ? View("Form", model) : NotFound();
    }

    [HttpPost]
    public Task<IActionResult> Edit(int id, PetEditVM model) => SaveAsync(id, model);

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await pets.DeleteAsync(UserId, id))
            return NotFound();
        Notify("Đã xóa thú cưng khỏi hồ sơ của bạn.");
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> SaveAsync(int? id, PetEditVM model)
    {
        ViewData["Title"] = id.HasValue ? "Sửa hồ sơ thú cưng" : "Thêm thú cưng";
        if (!CatalogOptions.PetTypes.Contains(model.Type))
            ModelState.AddModelError(nameof(model.Type), "Vui lòng chọn loài hợp lệ.");
        if (!ModelState.IsValid)
            return View("Form", model);

        if (!await pets.SaveAsync(UserId, id, model))
            return NotFound();

        Notify(id.HasValue ? "Đã cập nhật hồ sơ thú cưng." : "Đã thêm thú cưng.");
        return Url.IsLocalUrl(model.ReturnUrl) ? LocalRedirect(model.ReturnUrl!) : RedirectToAction(nameof(Index));
    }
}
