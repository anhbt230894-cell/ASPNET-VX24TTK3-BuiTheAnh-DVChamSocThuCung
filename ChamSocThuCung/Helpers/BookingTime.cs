using System.Globalization;
using ChamSocThuCung.Models.Entities;

namespace ChamSocThuCung.Helpers;

public static class BookingTime
{
    private static readonly TimeZoneInfo Vietnam = TimeZoneInfo.CreateCustomTimeZone("Việt Nam", TimeSpan.FromHours(7), "Việt Nam", "Việt Nam");

    public static DateTime ToUtc(DateTime local) => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), Vietnam);
    public static DateTime ToLocal(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Vietnam);
    public static string Display(DateTime utc) => ToLocal(utc).ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture);
    public static bool CanCancel(TrangThaiDon status, DateTime appointment, DateTime now) =>
        (status is TrangThaiDon.ChoXacNhan or TrangThaiDon.DaXacNhan) && appointment - now >= TimeSpan.FromHours(2);
}
