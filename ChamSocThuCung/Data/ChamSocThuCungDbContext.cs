using ChamSocThuCung.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Data;

public class ChamSocThuCungDbContext(DbContextOptions<ChamSocThuCungDbContext> options) : DbContext(options)
{
    public DbSet<VaiTro> VaiTro => Set<VaiTro>();
    public DbSet<NguoiDung> NguoiDung => Set<NguoiDung>();
    public DbSet<TokenDatLaiMatKhau> TokenDatLaiMatKhau => Set<TokenDatLaiMatKhau>();
    public DbSet<ThuCung> ThuCung => Set<ThuCung>();
    public DbSet<DichVu> DichVu => Set<DichVu>();
    public DbSet<NhanVien> NhanVien => Set<NhanVien>();
    public DbSet<DonDatLich> DonDatLich => Set<DonDatLich>();
    public DbSet<ChiTietDonDatLich> ChiTietDonDatLich => Set<ChiTietDonDatLich>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<VaiTro>().HasIndex(x => x.TenVaiTro).IsUnique();
        builder.Entity<NguoiDung>().HasIndex(x => x.Email).IsUnique();
        builder.Entity<NguoiDung>().Property(x => x.SoDienThoai).IsUnicode(false);
        builder.Entity<NguoiDung>().Property(x => x.MatKhauHash).IsConcurrencyToken();
        builder.Entity<NguoiDung>().Property(x => x.HoatDong).IsConcurrencyToken();
        builder.Entity<NguoiDung>().Property(x => x.PhienBanXacThuc).IsConcurrencyToken();
        builder.Entity<NguoiDung>().Property(x => x.NgayTao).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Entity<NhanVien>().Property(x => x.SoDienThoai).IsUnicode(false);
        builder.Entity<TokenDatLaiMatKhau>().HasIndex(x => x.Token).IsUnique();
        builder.Entity<TokenDatLaiMatKhau>().Property(x => x.Token).IsUnicode(false);
        builder.Entity<TokenDatLaiMatKhau>().Property(x => x.NgayTao).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Entity<ThuCung>().Property(x => x.CanNang).HasPrecision(5, 2);
        builder.Entity<DichVu>().Property(x => x.Gia).HasPrecision(12, 0);
        builder.Entity<DichVu>().ToTable(t => t.HasCheckConstraint("CK_DichVu_Gia_ThoiLuong", "[Gia] >= 0 AND [ThoiLuongPhut] > 0"));
        builder.Entity<DonDatLich>().Property(x => x.TongTien).HasPrecision(12, 0);
        builder.Entity<DonDatLich>().Property(x => x.NgayTao).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Entity<DonDatLich>().Property(x => x.TrangThai).IsConcurrencyToken();
        builder.Entity<DonDatLich>().HasIndex(x => x.TrangThai);
        builder.Entity<DonDatLich>().HasIndex(x => new { x.MaNhanVien, x.ThoiGianHen });
        builder.Entity<DonDatLich>().ToTable(t => t.HasCheckConstraint("CK_DonDatLich_TrangThai_ThoiLuong", "[TrangThai] BETWEEN 0 AND 4 AND [TongThoiLuongPhut] > 0"));
        builder.Entity<ChiTietDonDatLich>().Property(x => x.DonGia).HasPrecision(12, 0);
        builder.Entity<ChiTietDonDatLich>().HasIndex(x => new { x.MaDon, x.MaDichVu }).IsUnique();

        builder.Entity<NguoiDung>().HasOne(x => x.VaiTro).WithMany().HasForeignKey(x => x.MaVaiTro);
        builder.Entity<TokenDatLaiMatKhau>().HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.MaNguoiDung);
        builder.Entity<ThuCung>().HasOne(x => x.ChuNuoi).WithMany().HasForeignKey(x => x.MaChuNuoi);
        builder.Entity<DonDatLich>().HasOne(x => x.KhachHang).WithMany().HasForeignKey(x => x.MaKhachHang);
        builder.Entity<DonDatLich>().HasOne(x => x.ThuCung).WithMany().HasForeignKey(x => x.MaThuCung);
        builder.Entity<DonDatLich>().HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.MaNhanVien);
        builder.Entity<ChiTietDonDatLich>().HasOne(x => x.DonDatLich).WithMany(x => x.ChiTiet).HasForeignKey(x => x.MaDon);
        builder.Entity<ChiTietDonDatLich>().HasOne(x => x.DichVu).WithMany().HasForeignKey(x => x.MaDichVu);

        foreach (var key in builder.Model.GetEntityTypes().SelectMany(x => x.GetForeignKeys()))
            key.DeleteBehavior = key.DeclaringEntityType.ClrType == typeof(ChiTietDonDatLich)
                && key.PrincipalEntityType.ClrType == typeof(DonDatLich) ? DeleteBehavior.Cascade : DeleteBehavior.Restrict;

        builder.Entity<VaiTro>().HasData(
            new VaiTro { MaVaiTro = 1, TenVaiTro = Roles.Admin },
            new VaiTro { MaVaiTro = 2, TenVaiTro = Roles.Customer });
        builder.Entity<DichVu>().HasData(
            SampleService(1, "Tắm và sấy lông", "Tắm", "Tắm sạch, sấy khô và chải lông nhẹ nhàng tại nhà, giúp thú cưng sạch sẽ và có bộ lông gọn gàng.", 150000, 60, "service-1"),
            SampleService(2, "Cắt tỉa lông", "Cắt tỉa", "Cắt tỉa và tạo dáng theo đặc điểm bộ lông, giúp thú cưng gọn gàng, dễ chăm sóc và giữ nét đáng yêu.", 200000, 90, "service-2"),
            SampleService(3, "Vệ sinh tai và cắt móng", "Tắm", "Làm sạch vùng tai ngoài và cắt gọn móng, chăm sóc vệ sinh định kỳ cho thú cưng ngay tại nhà.", 80000, 30, "service-4"),
            SampleService(4, "Tiêm phòng tại nhà", "Y tế", "Bác sĩ thú y đến nhà theo lịch hẹn, trao đổi thông tin và đánh giá điều kiện tiêm phòng cho thú cưng.", 250000, 30, "service-7"),
            SampleService(5, "Trông giữ tại nhà", "Trông giữ", "Chăm sóc, cho ăn theo hướng dẫn và chơi cùng thú cưng tại nhà trong thời lượng đã đặt.", 100000, 120, "service-3"));
        builder.Entity<NhanVien>().HasData(
            new NhanVien { MaNhanVien = 1, HoTen = "Nguyễn Văn An", SoDienThoai = "0901000001" },
            new NhanVien { MaNhanVien = 2, HoTen = "Trần Thị Bình", SoDienThoai = "0901000002" });
    }

    private static DichVu SampleService(int id, string name, string category, string description, decimal price, int duration, string image) =>
        new() { MaDichVu = id, TenDichVu = name, LoaiDichVu = category, MoTa = description,
            Gia = price, ThoiLuongPhut = duration, HinhAnh = $"/images/{image}.png" };
}
