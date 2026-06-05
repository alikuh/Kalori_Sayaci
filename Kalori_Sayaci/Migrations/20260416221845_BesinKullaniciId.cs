using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kalori_Sayaci.Migrations
{
    /// <inheritdoc />
    public partial class BesinKullaniciId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KullaniciId",
                table: "Besinler",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "Besinler");
        }
    }
}
