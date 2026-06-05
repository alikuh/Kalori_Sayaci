using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kalori_Sayaci.Migrations
{
    /// <inheritdoc />
    public partial class GunBaslangicSaatiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GunBaslangicSaati",
                table: "Kullanicilar",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GunBaslangicSaati",
                table: "Kullanicilar");
        }
    }
}
