using System.Data;
using System.Globalization;
using ChamSocThuCung.Data;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Services;

public interface IBookingService
{
    Task<BookingCreateVM> PrepareFormAsync(int customerId, BookingCreateVM model);
    Task<(int? Id, string? Error)> CreateAsync(int customerId, BookingCreateVM model);
    Task<BookingListVM> ListAsync(int? customerId, TrangThaiDon? status, int page);
    Task<BookingDetailsVM?> DetailsAsync(int id, int? customerId);
    Task<string?> AssignAsync(int id, int staffId);
    Task<string?> CancelAsync(int id, int customerId, string reason);
    Task<string?> RejectAsync(int id, string reason);
    Task<string?> StartAsync(int id);
    Task<string?> CompleteAsync(int id);
}

public class BookingService(ChamSocThuCungDbContext db, TimeProvider clock) : IBookingService
{
    private const string ConflictMessage = "Đơn vừa được cập nhật hoặc lịch nhân viên đã thay đổi. Vui lòng thử lại.";
    private DateTime Now => clock.GetUtcNow().UtcDateTime;

    public async Task<BookingCreateVM> PrepareFormAsync(int customerId, BookingCreateVM model)
    {
        model.Pets = await db.ThuCung.AsNoTracking().Where(x => x.MaChuNuoi == customerId && !x.DaXoa)
            .OrderBy(x => x.TenThuCung).Select(x => new PetOption(x.MaThuCung, x.TenThuCung, x.Loai)).ToListAsync();
        model.Services = await db.DichVu.AsNoTracking().Where(x => x.HoatDong).OrderBy(x => x.MaDichVu)
            .Select(CatalogService.Project).ToListAsync();
        model.MinAppointment = BookingTime.ToLocal(Now.AddHours(2).AddMinutes(1)).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
        return model;
    }

    public async Task<(int? Id, string? Error)> CreateAsync(int customerId, BookingCreateVM model)
    {
        if (model.Appointment is not DateTime local || local.TimeOfDay < TimeSpan.FromHours(7) || local.TimeOfDay > TimeSpan.FromHours(20))
            return (null, "Vui lòng chọn giờ hẹn trong khung 07:00–20:00.");

        var appointment = BookingTime.ToUtc(local);
        if (appointment - Now < TimeSpan.FromHours(2))
            return (null, "Giờ hẹn phải cách hiện tại ít nhất 2 giờ.");

        var serviceIds = model.ServiceIds.Distinct().ToArray();
        if (serviceIds.Length == 0)
            return (null, "Vui lòng chọn ít nhất một dịch vụ.");

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var ownsPet = await db.ThuCung.AnyAsync(x => x.MaThuCung == model.PetId && x.MaChuNuoi == customerId && !x.DaXoa);
            if (!ownsPet)
                return (null, "Vui lòng chọn một thú cưng trong hồ sơ của bạn.");

            var services = await db.DichVu.AsNoTracking().Where(x => x.HoatDong && serviceIds.Contains(x.MaDichVu))
                .Select(x => new { x.MaDichVu, x.Gia, x.ThoiLuongPhut }).ToListAsync();
            if (services.Count != serviceIds.Length)
                return (null, "Có dịch vụ đã ngừng nhận lịch. Vui lòng chọn lại.");

            var total = services.Sum(x => x.Gia);
            var duration = services.Sum(x => (long)x.ThoiLuongPhut);
            if (total > 999999999999m || duration > int.MaxValue || duration > (DateTime.MaxValue - appointment).TotalMinutes)
                return (null, "Tổng giá hoặc thời lượng của các dịch vụ vượt quá giới hạn cho một đơn.");

            var order = new DonDatLich
            {
                MaKhachHang = customerId, MaThuCung = model.PetId!.Value,
                ThoiGianHen = appointment, TongThoiLuongPhut = (int)duration,
                DiaChiThucHien = model.Address!.Trim(), GhiChu = model.Notes?.Trim(),
                TongTien = total,
                ChiTiet = services.Select(x => new ChiTietDonDatLich { MaDichVu = x.MaDichVu, DonGia = x.Gia }).ToList()
            };
            db.DonDatLich.Add(order);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return (order.MaDon, null);
        }
        catch (Exception exception) when (SqlErrors.IsConflict(exception))
        {
            return (null, "Dữ liệu đặt lịch vừa thay đổi. Vui lòng thử lại.");
        }
    }

    public async Task<BookingListVM> ListAsync(int? customerId, TrangThaiDon? status, int page)
    {
        var query = Orders(customerId);
        if (status.HasValue)
            query = query.Where(x => x.TrangThai == status.Value);
        return new(await query.OrderByDescending(x => x.MaDon)
            .Select(x => new BookingRow(x.MaDon, x.ThuCung.TenThuCung, x.KhachHang.HoTen,
                x.NhanVien == null ? null : x.NhanVien.HoTen, x.ThoiGianHen, x.TongTien, x.TrangThai)).PageAsync(page), status);
    }

    public async Task<BookingDetailsVM?> DetailsAsync(int id, int? customerId)
    {
        var order = await Orders(customerId).Include(x => x.ThuCung).Include(x => x.KhachHang).Include(x => x.NhanVien)
            .Include(x => x.ChiTiet).ThenInclude(x => x.DichVu).SingleOrDefaultAsync(x => x.MaDon == id);
        if (order is null)
            return null;

        var row = new BookingRow(order.MaDon, order.ThuCung.TenThuCung, order.KhachHang.HoTen,
            order.NhanVien?.HoTen, order.ThoiGianHen, order.TongTien, order.TrangThai);
        var details = new BookingDetailsVM(row, order.DiaChiThucHien, order.GhiChu, order.LyDoHuy,
            order.KhachHang.SoDienThoai, order.TongThoiLuongPhut,
            order.ChiTiet.OrderBy(x => x.MaChiTiet).Select(x => new BookingServiceItem(x.DichVu.TenDichVu, x.DonGia)).ToList(),
            customerId.HasValue && BookingTime.CanCancel(order.TrangThai, order.ThoiGianHen, Now));

        if (!customerId.HasValue && order.TrangThai == TrangThaiDon.ChoXacNhan)
            details.FreeStaff = await FreeStaff(order).OrderBy(x => x.HoTen).ThenBy(x => x.MaNhanVien)
                .Select(x => new StaffOption(x.MaNhanVien, x.HoTen)).ToListAsync();
        return details;
    }

    public async Task<string?> AssignAsync(int id, int staffId)
    {
        // Serializable protects the employee's appointment range across simultaneous assignments.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var order = await db.DonDatLich.FindAsync(id);
            if (order?.TrangThai != TrangThaiDon.ChoXacNhan)
                return "Chỉ có thể phân công đơn đang chờ xác nhận.";

            if (!await FreeStaff(order).AnyAsync(x => x.MaNhanVien == staffId))
                return "Nhân viên đã bận trong khung giờ này hoặc đã ngưng hoạt động.";

            order.MaNhanVien = staffId;
            order.TrangThai = TrangThaiDon.DaXacNhan;
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return null;
        }
        catch (Exception exception) when (SqlErrors.IsConflict(exception)) { return ConflictMessage; }
    }

    public async Task<string?> CancelAsync(int id, int customerId, string reason)
    {
        var order = await db.DonDatLich.SingleOrDefaultAsync(x => x.MaDon == id && x.MaKhachHang == customerId);
        if (order is null || !BookingTime.CanCancel(order.TrangThai, order.ThoiGianHen, Now))
            return "Chỉ có thể hủy đơn của bạn đang chờ hoặc đã xác nhận và còn ít nhất 2 giờ trước giờ hẹn.";

        order.LyDoHuy = reason.Trim();
        return await SaveStatusAsync(order, TrangThaiDon.DaHuy);
    }

    public Task<string?> RejectAsync(int id, string reason) =>
        TransitionAsync(id, TrangThaiDon.ChoXacNhan, TrangThaiDon.DaHuy, reason.Trim());

    public Task<string?> StartAsync(int id) => TransitionAsync(id, TrangThaiDon.DaXacNhan, TrangThaiDon.DangThucHien);
    public Task<string?> CompleteAsync(int id) => TransitionAsync(id, TrangThaiDon.DangThucHien, TrangThaiDon.HoanThanh);

    private async Task<string?> TransitionAsync(int id, TrangThaiDon from, TrangThaiDon to, string? reason = null)
    {
        var order = await db.DonDatLich.FindAsync(id);
        if (order?.TrangThai != from)
            return "Trạng thái hiện tại của đơn không cho phép thao tác này.";

        if (reason is not null)
            order.LyDoHuy = reason;
        return await SaveStatusAsync(order, to);
    }

    private async Task<string?> SaveStatusAsync(DonDatLich order, TrangThaiDon status)
    {
        order.TrangThai = status;
        try { await db.SaveChangesAsync(); }
        catch (Exception exception) when (SqlErrors.IsConflict(exception)) { return ConflictMessage; }
        return null;
    }

    private IQueryable<DonDatLich> Orders(int? customerId) =>
        db.DonDatLich.AsNoTracking().Where(x => !customerId.HasValue || x.MaKhachHang == customerId);

    private IQueryable<NhanVien> FreeStaff(DonDatLich order)
    {
        var start = order.ThoiGianHen;
        var end = start.AddMinutes(order.TongThoiLuongPhut);
        return db.NhanVien.AsNoTracking().Where(staff => staff.HoatDong && !db.DonDatLich.Any(other =>
            other.MaNhanVien == staff.MaNhanVien &&
            (other.TrangThai == TrangThaiDon.DaXacNhan || other.TrangThai == TrangThaiDon.DangThucHien) &&
            other.ThoiGianHen < end && other.ThoiGianHen.AddMinutes(other.TongThoiLuongPhut) > start));
    }
}
