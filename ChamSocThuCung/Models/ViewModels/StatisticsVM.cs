using ChamSocThuCung.Models.Entities;

namespace ChamSocThuCung.Models.ViewModels;

public enum StatisticsPeriod
{
    All,
    Today,
    ThisMonth
}

public record BookingStatusTotal(TrangThaiDon Status, int Count);

public record StatisticsVM(
    StatisticsPeriod Period,
    IReadOnlyList<BookingStatusTotal> BookingStatuses,
    decimal CompletedRevenue,
    int Customers,
    int VisibleServices,
    int ActiveStaff)
{
    public int TotalBookings => BookingStatuses.Sum(x => x.Count);
    public int CompletedBookings => BookingStatuses.Single(x => x.Status == TrangThaiDon.HoanThanh).Count;
}
