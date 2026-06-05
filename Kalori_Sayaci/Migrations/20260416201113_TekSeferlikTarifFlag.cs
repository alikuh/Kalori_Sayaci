using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kalori_Sayaci.Migrations
{
    /// <inheritdoc />
    public partial class TekSeferlikTarifFlag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "TekSeferlikMi",
                table: "Tarifler",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TekSeferlikMi",
                table: "Tarifler");
        }
    }
}
