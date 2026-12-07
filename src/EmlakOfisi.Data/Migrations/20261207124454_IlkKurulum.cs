using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmlakOfisi.Data.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Danismanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KomisyonOrani = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    IseBaslamaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Danismanlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ButceMin = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ButceMax = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emlaklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Metrekare = table.Column<double>(type: "float", nullable: false),
                    Il = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ilce = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Mahalle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    YayinTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DanismanId = table.Column<int>(type: "int", nullable: false),
                    EmlakTipi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Imar = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Ada = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Parsel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    KaksOrani = table.Column<double>(type: "float", nullable: true),
                    TapuHazirMi = table.Column<bool>(type: "bit", nullable: true),
                    OdaSayisi = table.Column<int>(type: "int", nullable: true),
                    SalonSayisi = table.Column<int>(type: "int", nullable: true),
                    Kat = table.Column<int>(type: "int", nullable: true),
                    BinaKatSayisi = table.Column<int>(type: "int", nullable: true),
                    Aidat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Isitma = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AsansorVarMi = table.Column<bool>(type: "bit", nullable: true),
                    BalkonVarMi = table.Column<bool>(type: "bit", nullable: true),
                    BinaYasi = table.Column<int>(type: "int", nullable: true),
                    KullanimAlani = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VitrinVarMi = table.Column<bool>(type: "bit", nullable: true),
                    KatSayisi = table.Column<int>(type: "int", nullable: true),
                    DevirBedeli = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    KdvDahilMi = table.Column<bool>(type: "bit", nullable: true),
                    ArsaAlani = table.Column<double>(type: "float", nullable: true),
                    BahceVarMi = table.Column<bool>(type: "bit", nullable: true),
                    HavuzVarMi = table.Column<bool>(type: "bit", nullable: true),
                    GarajVarMi = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emlaklar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Emlaklar_Danismanlar_DanismanId",
                        column: x => x.DanismanId,
                        principalTable: "Danismanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Talepler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    MinFiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MaxFiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MinMetrekare = table.Column<double>(type: "float", nullable: true),
                    OdaSayisi = table.Column<int>(type: "int", nullable: true),
                    Il = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Ilce = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IstenenTur = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Talepler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Talepler_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Gorusmeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    EmlakId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Sonuc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    VerilenTeklif = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gorusmeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gorusmeler_Emlaklar_EmlakId",
                        column: x => x.EmlakId,
                        principalTable: "Emlaklar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gorusmeler_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Emlaklar_DanismanId",
                table: "Emlaklar",
                column: "DanismanId");

            migrationBuilder.CreateIndex(
                name: "IX_Emlaklar_Fiyat",
                table: "Emlaklar",
                column: "Fiyat");

            migrationBuilder.CreateIndex(
                name: "IX_Emlaklar_Il_Ilce",
                table: "Emlaklar",
                columns: new[] { "Il", "Ilce" });

            migrationBuilder.CreateIndex(
                name: "IX_Gorusmeler_EmlakId",
                table: "Gorusmeler",
                column: "EmlakId");

            migrationBuilder.CreateIndex(
                name: "IX_Gorusmeler_MusteriId",
                table: "Gorusmeler",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Talepler_MusteriId",
                table: "Talepler",
                column: "MusteriId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Gorusmeler");

            migrationBuilder.DropTable(
                name: "Talepler");

            migrationBuilder.DropTable(
                name: "Emlaklar");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "Danismanlar");
        }
    }
}
