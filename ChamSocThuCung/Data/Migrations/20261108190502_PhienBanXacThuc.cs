using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChamSocThuCung.Data.Migrations
{
    /// <inheritdoc />
    public partial class PhienBanXacThuc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PhienBanXacThuc",
                table: "NguoiDung",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhienBanXacThuc",
                table: "NguoiDung");
        }
    }
}
