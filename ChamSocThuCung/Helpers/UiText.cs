using System.Globalization;
using ChamSocThuCung.Models.Entities;

namespace ChamSocThuCung.Helpers;

public static class UiText
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    public static string Money(decimal amount) => $"{amount.ToString("N0", Vietnamese)} ₫";

    public static string Status(TrangThaiDon status) => status switch
    {
        TrangThaiDon.ChoXacNhan => "Chờ xác nhận",
        TrangThaiDon.DaXacNhan => "Đã xác nhận",
        TrangThaiDon.DangThucHien => "Đang thực hiện",
        TrangThaiDon.HoanThanh => "Hoàn thành",
        TrangThaiDon.DaHuy => "Đã hủy",
        _ => "Không xác định"
    };
}
