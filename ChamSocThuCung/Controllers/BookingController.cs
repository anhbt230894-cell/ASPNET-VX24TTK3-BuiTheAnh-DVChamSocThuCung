using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Controllers;

[Authorize(Roles = Roles.Customer)]
public class BookingController(IBookingService booking, IAuthService auth) : AppController
{
    public IActionResult Index() => RedirectToAction(nameof(History));

    [HttpGet]
    public async Task<IActionResult> Create(int? serviceId)
    {
        var model = await booking.PrepareFormAsync(UserId, new BookingCreateVM());
        if (model.Pets.Count == 0)
        {
            Notify("Hãy thêm thú cưng trước khi đặt lịch.");
            return RedirectToAction("Create", "Pet", new { returnUrl = Url.Action(nameof(Create), new { serviceId }) });
        }

        if (model.Pets.Count == 1)
            model.PetId = model.Pets[0].Id;
        if (serviceId.HasValue && model.Services.Any(x => x.Id == serviceId.Value))
            model.ServiceIds.Add(serviceId.Value);
        model.Address = (await auth.GetProfileAsync(UserId)).Address;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(BookingCreateVM model)
    {
        if (ModelState.IsValid)
        {
            var (id, error) = await booking.CreateAsync(UserId, model);
            if (id.HasValue)
            {
                Notify($"Đã gửi yêu cầu đặt lịch #{id.Value}.");
                return RedirectToAction(nameof(Success), new { id });
            }
            ModelState.AddModelError("", error!);
        }
        return View(await booking.PrepareFormAsync(UserId, model));
    }

    public async Task<IActionResult> History(TrangThaiDon? trangThai, int page = 1) =>
        View(await booking.ListAsync(UserId, trangThai, page));

    public async Task<IActionResult> Details(int id) =>
        await booking.DetailsAsync(id, UserId) is { } model ? View(model) : NotFound();

    public async Task<IActionResult> Success(int id) =>
        await booking.DetailsAsync(id, UserId) is { } model ? View(model) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Cancel(int id, ReasonVM model)
    {
        var error = ModelState.IsValid ? await booking.CancelAsync(id, UserId, model.Reason) : "Vui lòng nhập lý do hủy, tối đa 250 ký tự.";
        NotifyResult(error, "Đã hủy lịch hẹn.");
        return error is null ? RedirectToAction(nameof(History)) : RedirectToAction(nameof(Details), new { id });
    }
}
