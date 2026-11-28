using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Areas.Admin.Controllers;

public class StaffController(StaffService staff) : AdminController
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        ViewData["Search"] = search;
        return View(await staff.ListAsync(search, page));
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Thêm nhân viên";
        return View("Form", new StaffEditVM());
    }

    [HttpPost]
    public Task<IActionResult> Create(StaffEditVM model) => SaveAsync(null, model);

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        ViewData["Title"] = "Sửa nhân viên";
        if (await staff.GetAsync(id) is { } model)
            return View("Form", model);
        Notify("Không tìm thấy nhân viên cần cập nhật. Vui lòng tải lại danh sách.", error: true);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> Edit(int id, StaffEditVM model) => SaveAsync(id, model);

    [HttpPost]
    public async Task<IActionResult> SetActive(int id, bool active)
    {
        if (!await staff.SetActiveAsync(id, active))
        {
            Notify("Không thể thay đổi trạng thái vì nhân viên không còn tồn tại.", error: true);
            return RedirectToAction(nameof(Index));
        }
        Notify(active ? "Đã kích hoạt nhân viên." : "Đã ngưng hoạt động nhân viên.");
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> SaveAsync(int? id, StaffEditVM model)
    {
        ViewData["Title"] = id.HasValue ? "Sửa nhân viên" : "Thêm nhân viên";
        if (!ModelState.IsValid)
            return View("Form", model);
        if (!await staff.SaveAsync(id, model))
        {
            Notify("Không thể lưu vì nhân viên không còn tồn tại. Vui lòng tải lại danh sách.", error: true);
            return RedirectToAction(nameof(Index));
        }
        Notify(id.HasValue ? "Đã cập nhật nhân viên." : "Đã thêm nhân viên.");
        return RedirectToAction(nameof(Index));
    }
}
