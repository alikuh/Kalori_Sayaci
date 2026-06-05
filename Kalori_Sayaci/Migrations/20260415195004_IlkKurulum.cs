using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kalori_Sayaci.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Besinler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Birim = table.Column<int>(type: "int", nullable: false),
                    Kalori = table.Column<double>(type: "float", nullable: false),
                    Protein = table.Column<double>(type: "float", nullable: false),
                    Karbonhidrat = table.Column<double>(type: "float", nullable: false),
                    Yag = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Besinler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Yas = table.Column<int>(type: "int", nullable: false),
                    Kilo = table.Column<double>(type: "float", nullable: false),
                    Boy = table.Column<double>(type: "float", nullable: false),
                    Cinsiyet = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tarifler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarifler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tarifler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GunlukKayitlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TuketimTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OgunTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    BesinId = table.Column<int>(type: "int", nullable: true),
                    TarifId = table.Column<int>(type: "int", nullable: true),
                    TuketilenMiktar = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GunlukKayitlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GunlukKayitlar_Besinler_BesinId",
                        column: x => x.BesinId,
                        principalTable: "Besinler",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GunlukKayitlar_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GunlukKayitlar_Tarifler_TarifId",
                        column: x => x.TarifId,
                        principalTable: "Tarifler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TarifMalzemeleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TarifId = table.Column<int>(type: "int", nullable: false),
                    BesinId = table.Column<int>(type: "int", nullable: false),
                    Miktar = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TarifMalzemeleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TarifMalzemeleri_Besinler_BesinId",
                        column: x => x.BesinId,
                        principalTable: "Besinler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TarifMalzemeleri_Tarifler_TarifId",
                        column: x => x.TarifId,
                        principalTable: "Tarifler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GunlukKayitlar_BesinId",
                table: "GunlukKayitlar",
                column: "BesinId");

            migrationBuilder.CreateIndex(
                name: "IX_GunlukKayitlar_KullaniciId",
                table: "GunlukKayitlar",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_GunlukKayitlar_TarifId",
                table: "GunlukKayitlar",
                column: "TarifId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarifler_KullaniciId",
                table: "Tarifler",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TarifMalzemeleri_BesinId",
                table: "TarifMalzemeleri",
                column: "BesinId");

            migrationBuilder.CreateIndex(
                name: "IX_TarifMalzemeleri_TarifId",
                table: "TarifMalzemeleri",
                column: "TarifId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GunlukKayitlar");

            migrationBuilder.DropTable(
                name: "TarifMalzemeleri");

            migrationBuilder.DropTable(
                name: "Besinler");

            migrationBuilder.DropTable(
                name: "Tarifler");

            migrationBuilder.DropTable(
                name: "Kullanicilar");
        }
    }
}
