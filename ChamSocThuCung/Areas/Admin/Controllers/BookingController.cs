using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Areas.Admin.Controllers;

public class BookingController(IBookingService booking) : AdminController
{
    public async Task<IActionResult> Index(TrangThaiDon? trangThai, int page = 1) =>
        View(await booking.ListAsync(null, trangThai, page));

    public async Task<IActionResult> Details(int id)
    {
        if (await booking.DetailsAsync(id, null) is { } model)
            return View(model);
        Notify("Không tìm thấy đơn đặt lịch. Vui lòng tải lại danh sách.", error: true);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Assign(int id) => RedirectToAction(nameof(Details), new { id });

    [HttpPost]
    public Task<IActionResult> Assign(int id, int staffId) =>
        FinishAsync(id, staffId > 0 ? booking.AssignAsync(id, staffId) : Task.FromResult<string?>("Vui lòng chọn nhân viên."),
            "Đã xác nhận đơn và phân công nhân viên.");

    [HttpPost]
    public Task<IActionResult> Reject(int id, ReasonVM model) => FinishAsync(id,
        ModelState.IsValid ? booking.RejectAsync(id, model.Reason) : Task.FromResult<string?>("Vui lòng nhập lý do từ chối, tối đa 250 ký tự."),
        "Đã từ chối đơn đặt lịch.");

    [HttpPost]
    public Task<IActionResult> Start(int id) =>
        FinishAsync(id, booking.StartAsync(id), "Đã chuyển đơn sang đang thực hiện.");

    [HttpPost]
    public Task<IActionResult> Complete(int id) =>
        FinishAsync(id, booking.CompleteAsync(id), "Đã cập nhật đơn hoàn thành.");

    private async Task<IActionResult> FinishAsync(int id, Task<string?> result, string success)
    {
        NotifyResult(await result, success);
        return RedirectToAction(nameof(Details), new { id });
    }
}

