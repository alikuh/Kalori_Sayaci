using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kalori_Sayaci.Migrations
{
    /// <inheritdoc />
    public partial class KullaniciHedefleriEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "HedefKalori",
                table: "Kullanicilar",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "HedefKarbonhidrat",
                table: "Kullanicilar",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "HedefProtein",
                table: "Kullanicilar",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "HedefYag",
                table: "Kullanicilar",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HedefKalori",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "HedefKarbonhidrat",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "HedefProtein",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "HedefYag",
                table: "Kullanicilar");
        }
    }
}
