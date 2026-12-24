using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TatliDukkaniMvc.Migrations
{
    /// <inheritdoc />
    public partial class SiparisBelgesiEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SiparisBelgeleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiparisId = table.Column<int>(type: "int", nullable: false),
                    YukleyenKullaniciId = table.Column<int>(type: "int", nullable: false),
                    OrijinalDosyaAdi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DosyaYolu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    YuklenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiparisBelgeleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiparisBelgeleri_Kullanicilar_YukleyenKullaniciId",
                        column: x => x.YukleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiparisBelgeleri_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SiparisBelgeleri_SiparisId",
                table: "SiparisBelgeleri",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_SiparisBelgeleri_YukleyenKullaniciId",
                table: "SiparisBelgeleri",
                column: "YukleyenKullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiparisBelgeleri");
        }
    }
}
