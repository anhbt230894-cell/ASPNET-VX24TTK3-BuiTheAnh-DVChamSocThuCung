using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Areas.Admin.Controllers;

public class ServiceController(CatalogService catalog, IWebHostEnvironment environment,
    ILogger<ServiceController> logger) : AdminController
{
    public async Task<IActionResult> Index(string? search, string? category, int page = 1) =>
        View(await catalog.ListAsync(search, category, page, includeInactive: true));

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Thêm dịch vụ";
        return View("Form", new ServiceEditVM());
    }

    [HttpPost]
    public Task<IActionResult> Create(ServiceEditVM model) => SaveAsync(null, model);

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        ViewData["Title"] = "Sửa dịch vụ";
        if (await catalog.GetEditAsync(id) is { } model)
            return View("Form", model);
        Notify("Không tìm thấy dịch vụ cần cập nhật. Vui lòng tải lại danh sách.", error: true);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> Edit(int id, ServiceEditVM model) => SaveAsync(id, model);

    [HttpPost]
    public async Task<IActionResult> SetActive(int id, bool active)
    {
        if (!await catalog.SetActiveAsync(id, active))
        {
            Notify("Không thể thay đổi trạng thái vì dịch vụ không còn tồn tại.", error: true);
            return RedirectToAction(nameof(Index));
        }
        Notify(active ? "Đã hiển thị dịch vụ." : "Đã ẩn dịch vụ.");
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> SaveAsync(int? id, ServiceEditVM model)
    {
        ViewData["Title"] = id.HasValue ? "Sửa dịch vụ" : "Thêm dịch vụ";
        if (!CatalogOptions.Categories.Contains(model.Category))
            ModelState.AddModelError(nameof(model.Category), "Vui lòng chọn loại dịch vụ hợp lệ.");
        if (model.Price is decimal price && decimal.Truncate(price) != price)
            ModelState.AddModelError(nameof(model.Price), "Giá phải là số nguyên đồng.");
        // Existing image paths come from the database, never from posted form values.
        var existing = id.HasValue ? await catalog.GetEditAsync(id.Value) : null;
        model.Image = existing?.Image;

        if (!ModelState.IsValid)
            return View("Form", model);
        if (id.HasValue && existing is null)
        {
            Notify("Không thể lưu vì dịch vụ không còn tồn tại. Vui lòng tải lại danh sách.", error: true);
            return RedirectToAction(nameof(Index));
        }

        string? uploadedPath = null;
        try
        {
            if (model.ImageFile is { } file)
            {
                var result = await ServiceImageUpload.SaveAsync(file, environment.WebRootPath, HttpContext.RequestAborted);
                if (result.Error is not null)
                {
                    ModelState.AddModelError(nameof(model.ImageFile), result.Error);
                    return View("Form", model);
                }
                uploadedPath = result.Path;
                model.Image = uploadedPath;
            }
            if (!await catalog.SaveAsync(id, model))
            {
                DeleteUpload(uploadedPath);
                Notify("Không thể lưu vì dịch vụ không còn tồn tại. Vui lòng tải lại danh sách.", error: true);
                return RedirectToAction(nameof(Index));
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            DeleteUpload(uploadedPath);
            logger.LogError(exception, "Không thể lưu dịch vụ hoặc ảnh dịch vụ {ServiceId}", id);
            model.Image = existing?.Image;
            ModelState.AddModelError("", "Chưa thể lưu dịch vụ. Vui lòng chọn lại ảnh và thử lại.");
            return View("Form", model);
        }

        Notify(id.HasValue ? "Đã cập nhật dịch vụ." : "Đã thêm dịch vụ.");
        return RedirectToAction(nameof(Index));
    }

    private void DeleteUpload(string? path)
    {
        if (path is null) return;
        try { System.IO.File.Delete(Path.Combine(environment.WebRootPath, "images", "services", Path.GetFileName(path))); }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        { logger.LogWarning(exception, "Không thể dọn ảnh tải lên chưa được sử dụng"); }
    }
}
