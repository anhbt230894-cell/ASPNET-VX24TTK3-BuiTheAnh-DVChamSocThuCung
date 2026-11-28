using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChamSocThuCung.Data.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DichVu",
                columns: table => new
                {
                    MaDichVu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDichVu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LoaiDichVu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gia = table.Column<decimal>(type: "decimal(12,0)", precision: 12, scale: 0, nullable: false),
                    ThoiLuongPhut = table.Column<int>(type: "int", nullable: false),
                    HinhAnh = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    HoatDong = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DichVu", x => x.MaDichVu);
                    table.CheckConstraint("CK_DichVu_Gia_ThoiLuong", "[Gia] >= 0 AND [ThoiLuongPhut] > 0");
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    MaNhanVien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    HoatDong = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.MaNhanVien);
                });

            migrationBuilder.CreateTable(
                name: "VaiTro",
                columns: table => new
                {
                    MaVaiTro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVaiTro = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTro", x => x.MaVaiTro);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDung",
                columns: table => new
                {
                    MaNguoiDung = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaVaiTro = table.Column<int>(type: "int", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    MatKhauHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    HoatDong = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDung", x => x.MaNguoiDung);
                    table.ForeignKey(
                        name: "FK_NguoiDung_VaiTro_MaVaiTro",
                        column: x => x.MaVaiTro,
                        principalTable: "VaiTro",
                        principalColumn: "MaVaiTro",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThuCung",
                columns: table => new
                {
                    MaThuCung = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaChuNuoi = table.Column<int>(type: "int", nullable: false),
                    TenThuCung = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Loai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Giong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Tuoi = table.Column<int>(type: "int", nullable: true),
                    CanNang = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThuCung", x => x.MaThuCung);
                    table.ForeignKey(
                        name: "FK_ThuCung_NguoiDung_MaChuNuoi",
                        column: x => x.MaChuNuoi,
                        principalTable: "NguoiDung",
                        principalColumn: "MaNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TokenDatLaiMatKhau",
                columns: table => new
                {
                    MaToken = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNguoiDung = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    HetHanLuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaSuDung = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TokenDatLaiMatKhau", x => x.MaToken);
                    table.ForeignKey(
                        name: "FK_TokenDatLaiMatKhau_NguoiDung_MaNguoiDung",
                        column: x => x.MaNguoiDung,
                        principalTable: "NguoiDung",
                        principalColumn: "MaNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DonDatLich",
                columns: table => new
                {
                    MaDon = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKhachHang = table.Column<int>(type: "int", nullable: false),
                    MaThuCung = table.Column<int>(type: "int", nullable: false),
                    MaNhanVien = table.Column<int>(type: "int", nullable: true),
                    ThoiGianHen = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TongThoiLuongPhut = table.Column<int>(type: "int", nullable: false),
                    DiaChiThucHien = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TongTien = table.Column<decimal>(type: "decimal(12,0)", precision: 12, scale: 0, nullable: false),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false),
                    LyDoHuy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonDatLich", x => x.MaDon);
                    table.CheckConstraint("CK_DonDatLich_TrangThai_ThoiLuong", "[TrangThai] BETWEEN 0 AND 4 AND [TongThoiLuongPhut] > 0");
                    table.ForeignKey(
                        name: "FK_DonDatLich_NguoiDung_MaKhachHang",
                        column: x => x.MaKhachHang,
                        principalTable: "NguoiDung",
                        principalColumn: "MaNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DonDatLich_NhanVien_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NhanVien",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DonDatLich_ThuCung_MaThuCung",
                        column: x => x.MaThuCung,
                        principalTable: "ThuCung",
                        principalColumn: "MaThuCung",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietDonDatLich",
                columns: table => new
                {
                    MaChiTiet = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDon = table.Column<int>(type: "int", nullable: false),
                    MaDichVu = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(12,0)", precision: 12, scale: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietDonDatLich", x => x.MaChiTiet);
                    table.ForeignKey(
                        name: "FK_ChiTietDonDatLich_DichVu_MaDichVu",
                        column: x => x.MaDichVu,
                        principalTable: "DichVu",
                        principalColumn: "MaDichVu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietDonDatLich_DonDatLich_MaDon",
                        column: x => x.MaDon,
                        principalTable: "DonDatLich",
                        principalColumn: "MaDon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "DichVu",
                columns: new[] { "MaDichVu", "Gia", "HinhAnh", "HoatDong", "LoaiDichVu", "MoTa", "TenDichVu", "ThoiLuongPhut" },
                values: new object[,]
                {
                    { 1, 150000m, "/images/service-1.png", true, "Tắm", "Tắm sạch, sấy khô và chải lông nhẹ nhàng ngay tại nhà.", "Tắm và sấy lông", 60 },
                    { 2, 200000m, "/images/service-2.png", true, "Cắt tỉa", "Cắt tỉa gọn gàng và tạo kiểu phù hợp với từng giống thú cưng.", "Cắt tỉa lông", 90 },
                    { 3, 80000m, "/images/service-4.png", true, "Tắm", "Vệ sinh tai và cắt móng cẩn thận để bé thoải mái khi vận động.", "Vệ sinh tai và cắt móng", 30 },
                    { 4, 250000m, "/images/service-7.png", true, "Y tế", "Bác sĩ thú y đến tận nhà để thực hiện tiêm phòng theo lịch hẹn.", "Tiêm phòng tại nhà", 30 },
                    { 5, 100000m, "/images/service-3.png", true, "Trông giữ", "Chăm sóc, cho ăn và chơi cùng thú cưng trong không gian quen thuộc.", "Trông giữ tại nhà", 120 }
                });

            migrationBuilder.InsertData(
                table: "NhanVien",
                columns: new[] { "MaNhanVien", "HoTen", "HoatDong", "SoDienThoai" },
                values: new object[,]
                {
                    { 1, "Nguyễn Văn An", true, "0901000001" },
                    { 2, "Trần Thị Bình", true, "0901000002" }
                });

            migrationBuilder.InsertData(
                table: "VaiTro",
                columns: new[] { "MaVaiTro", "TenVaiTro" },
                values: new object[,]
                {
                    { 1, "QuanTri" },
                    { 2, "KhachHang" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonDatLich_MaDichVu",
                table: "ChiTietDonDatLich",
                column: "MaDichVu");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonDatLich_MaDon_MaDichVu",
                table: "ChiTietDonDatLich",
                columns: new[] { "MaDon", "MaDichVu" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DonDatLich_MaKhachHang",
                table: "DonDatLich",
                column: "MaKhachHang");

            migrationBuilder.CreateIndex(
                name: "IX_DonDatLich_MaNhanVien_ThoiGianHen",
                table: "DonDatLich",
                columns: new[] { "MaNhanVien", "ThoiGianHen" });

            migrationBuilder.CreateIndex(
                name: "IX_DonDatLich_MaThuCung",
                table: "DonDatLich",
                column: "MaThuCung");

            migrationBuilder.CreateIndex(
                name: "IX_DonDatLich_TrangThai",
                table: "DonDatLich",
                column: "TrangThai");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDung_Email",
                table: "NguoiDung",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDung_MaVaiTro",
                table: "NguoiDung",
                column: "MaVaiTro");

            migrationBuilder.CreateIndex(
                name: "IX_ThuCung_MaChuNuoi",
                table: "ThuCung",
                column: "MaChuNuoi");

            migrationBuilder.CreateIndex(
                name: "IX_TokenDatLaiMatKhau_MaNguoiDung",
                table: "TokenDatLaiMatKhau",
                column: "MaNguoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_TokenDatLaiMatKhau_Token",
                table: "TokenDatLaiMatKhau",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VaiTro_TenVaiTro",
                table: "VaiTro",
                column: "TenVaiTro",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietDonDatLich");

            migrationBuilder.DropTable(
                name: "TokenDatLaiMatKhau");

            migrationBuilder.DropTable(
                name: "DichVu");

            migrationBuilder.DropTable(
                name: "DonDatLich");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "ThuCung");

            migrationBuilder.DropTable(
                name: "NguoiDung");

            migrationBuilder.DropTable(
                name: "VaiTro");
        }
    }
}
