using ChamSocThuCung.Data;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models.Entities;
using ChamSocThuCung.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Services;

public class StatisticsService(ChamSocThuCungDbContext db, TimeProvider clock)
{
    public async Task<StatisticsVM> GetAsync(StatisticsPeriod period)
    {
        var today = BookingTime.ToLocal(clock.GetUtcNow().UtcDateTime).Date;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        (DateTime Start, DateTime End)? range = period switch
        {
            StatisticsPeriod.Today => (today, today.AddDays(1)),
            StatisticsPeriod.ThisMonth => (monthStart, monthStart.AddMonths(1)),
            _ => null
        };

        var orders = db.DonDatLich.AsNoTracking();
        if (range is { } dates)
        {
            var start = BookingTime.ToUtc(dates.Start);
            var end = BookingTime.ToUtc(dates.End);
            orders = orders.Where(x => x.ThoiGianHen >= start && x.ThoiGianHen < end);
        }

        var totals = await orders.GroupBy(x => x.TrangThai)
            .Select(group => new { Status = group.Key, Count = group.Count(), Amount = group.Sum(x => x.TongTien) })
            .ToDictionaryAsync(x => x.Status);
        var statuses = Enum.GetValues<TrangThaiDon>()
            .Select(status => new BookingStatusTotal(status, totals.GetValueOrDefault(status)?.Count ?? 0))
            .ToArray();

        return new StatisticsVM(
            period, statuses, totals.GetValueOrDefault(TrangThaiDon.HoanThanh)?.Amount ?? 0m,
            await db.NguoiDung.CountAsync(x => x.VaiTro.TenVaiTro == Roles.Customer),
            await db.DichVu.CountAsync(x => x.HoatDong),
            await db.NhanVien.CountAsync(x => x.HoatDong));
    }
}
