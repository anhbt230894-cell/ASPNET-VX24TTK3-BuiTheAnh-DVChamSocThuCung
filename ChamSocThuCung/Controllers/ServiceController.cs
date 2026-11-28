using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Controllers;

public class ServiceController(CatalogService catalog) : Controller
{
    public async Task<IActionResult> Index(string? search, string? category, int page = 1) =>
        View(await catalog.ListAsync(search, category, page));

    public async Task<IActionResult> Details(int id) =>
        await catalog.GetAsync(id) is { } item ? View(item) : NotFound();
}
