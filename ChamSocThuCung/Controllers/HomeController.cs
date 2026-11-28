using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Controllers;

public class HomeController(CatalogService catalog) : Controller
{
    public async Task<IActionResult> Index() => View(await catalog.FeaturedAsync());

    [AllowAnonymous, IgnoreAntiforgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Error(int? id) => View(model: (id ?? StatusCodes.Status500InternalServerError) switch
    {
        400 => "Yêu cầu không hợp lệ. Vui lòng tải lại trang rồi thử lại.",
        403 => "Bạn không có quyền truy cập trang này.",
        404 => "Không tìm thấy trang hoặc dữ liệu bạn yêu cầu.",
        429 => "Bạn đã gửi quá nhiều yêu cầu. Vui lòng thử lại sau một phút.",
        _ => "Đã có lỗi xảy ra. Vui lòng thử lại sau."
    });
}


