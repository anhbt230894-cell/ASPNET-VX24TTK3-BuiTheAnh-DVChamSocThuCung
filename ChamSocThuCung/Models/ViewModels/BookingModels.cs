using System.ComponentModel.DataAnnotations;
using ChamSocThuCung.Models.Entities;

namespace ChamSocThuCung.Models.ViewModels;

public record PetOption(int Id, string Name, string Type);
public record BookingServiceItem(string Name, decimal Price);
public record BookingRow(int Id, string Pet, string Customer, string? Staff, DateTime Appointment, decimal Total, TrangThaiDon Status);
public record BookingListVM(PagedList<BookingRow> Orders, TrangThaiDon? Status);
public record StaffOption(int Id, string Name);
public record BookingDetailsVM(BookingRow Order, string Address, string? Notes, string? Reason, string CustomerPhone,
    int Duration, List<BookingServiceItem> Services, bool CanCancel)
{
    public IReadOnlyList<StaffOption> FreeStaff { get; set; } = [];
}

public class BookingCreateVM
{
    [Display(Name = "Thú cưng")]
    [Required(ErrorMessage = "Vui lòng chọn thú cưng.")]
    public int? PetId { get; set; }

    [Display(Name = "Dịch vụ")]
    [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất một dịch vụ.")]
    public List<int> ServiceIds { get; set; } = [];

    [Display(Name = "Ngày giờ hẹn")]
    [Required(ErrorMessage = "Vui lòng chọn ngày giờ hẹn.")]
    public DateTime? Appointment { get; set; }

    [Display(Name = "Địa chỉ thực hiện")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ thực hiện.")]
    [StringLength(250, ErrorMessage = "Địa chỉ dài tối đa 250 ký tự.")]
    public string? Address { get; set; }

    [Display(Name = "Ghi chú")]
    [StringLength(300, ErrorMessage = "Ghi chú dài tối đa 300 ký tự.")]
    public string? Notes { get; set; }

    public IReadOnlyList<PetOption> Pets { get; set; } = [];
    public IReadOnlyList<ServiceItem> Services { get; set; } = [];
    public string MinAppointment { get; set; } = "";
}

public class ReasonVM
{
    [Required(ErrorMessage = "Vui lòng nhập lý do.")]
    [StringLength(250, ErrorMessage = "Lý do dài tối đa 250 ký tự.")]
    public string Reason { get; set; } = "";
}
