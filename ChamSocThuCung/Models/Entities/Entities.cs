using System.ComponentModel.DataAnnotations;

namespace ChamSocThuCung.Models.Entities;

public static class Roles
{
    public const string Admin = "QuanTri";
    public const string Customer = "KhachHang";
}

public enum TrangThaiDon : byte
{
    ChoXacNhan,
    DaXacNhan,
    DangThucHien,
    HoanThanh,
    DaHuy
}

public class VaiTro
{
    [Key] public int MaVaiTro { get; set; }
    [MaxLength(30)] public string TenVaiTro { get; set; } = "";
}

public class NguoiDung
{
    [Key] public int MaNguoiDung { get; set; }
    public int MaVaiTro { get; set; }
    [MaxLength(100)] public string HoTen { get; set; } = "";
    [MaxLength(100)] public string Email { get; set; } = "";
    [MaxLength(15)] public string SoDienThoai { get; set; } = "";
    [MaxLength(200)] public string MatKhauHash { get; set; } = "";
    [MaxLength(250)] public string? DiaChi { get; set; }
    public bool HoatDong { get; set; } = true;
    public int PhienBanXacThuc { get; set; }
    public DateTime NgayTao { get; set; }
    public VaiTro VaiTro { get; set; } = null!;
}

public class TokenDatLaiMatKhau
{
    [Key] public int MaToken { get; set; }
    public int MaNguoiDung { get; set; }
    [MaxLength(100)] public string Token { get; set; } = "";
    public DateTime HetHanLuc { get; set; }
    public bool DaSuDung { get; set; }
    public DateTime NgayTao { get; set; }
    public NguoiDung NguoiDung { get; set; } = null!;
}

public class ThuCung
{
    [Key] public int MaThuCung { get; set; }
    public int MaChuNuoi { get; set; }
    [MaxLength(50)] public string TenThuCung { get; set; } = "";
    [MaxLength(30)] public string Loai { get; set; } = "";
    [MaxLength(50)] public string? Giong { get; set; }
    public int? Tuoi { get; set; }
    public decimal? CanNang { get; set; }
    [MaxLength(300)] public string? GhiChu { get; set; }
    public bool DaXoa { get; set; }
    public NguoiDung ChuNuoi { get; set; } = null!;
}

public class DichVu
{
    [Key] public int MaDichVu { get; set; }
    [MaxLength(100)] public string TenDichVu { get; set; } = "";
    [MaxLength(50)] public string LoaiDichVu { get; set; } = "";
    public string? MoTa { get; set; }
    public decimal Gia { get; set; }
    public int ThoiLuongPhut { get; set; }
    [MaxLength(250)] public string? HinhAnh { get; set; }
    public bool HoatDong { get; set; } = true;
}

public class NhanVien
{
    [Key] public int MaNhanVien { get; set; }
    [MaxLength(100)] public string HoTen { get; set; } = "";
    [MaxLength(15)] public string SoDienThoai { get; set; } = "";
    public bool HoatDong { get; set; } = true;
}

public class DonDatLich
{
    [Key] public int MaDon { get; set; }
    public int MaKhachHang { get; set; }
    public int MaThuCung { get; set; }
    public int? MaNhanVien { get; set; }
    public DateTime ThoiGianHen { get; set; }
    public int TongThoiLuongPhut { get; set; }
    [MaxLength(250)] public string DiaChiThucHien { get; set; } = "";
    [MaxLength(300)] public string? GhiChu { get; set; }
    public decimal TongTien { get; set; }
    public TrangThaiDon TrangThai { get; set; }
    [MaxLength(250)] public string? LyDoHuy { get; set; }
    public DateTime NgayTao { get; set; }
    public NguoiDung KhachHang { get; set; } = null!;
    public ThuCung ThuCung { get; set; } = null!;
    public NhanVien? NhanVien { get; set; }
    public ICollection<ChiTietDonDatLich> ChiTiet { get; set; } = [];
}

public class ChiTietDonDatLich
{
    [Key] public int MaChiTiet { get; set; }
    public int MaDon { get; set; }
    public int MaDichVu { get; set; }
    public decimal DonGia { get; set; }
    public DonDatLich DonDatLich { get; set; } = null!;
    public DichVu DichVu { get; set; } = null!;
}
