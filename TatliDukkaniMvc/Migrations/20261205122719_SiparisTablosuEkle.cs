using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TatliDukkaniMvc.Migrations
{
    /// <inheritdoc />
    public partial class SiparisTablosuEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Siparisler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TatliKaydiId = table.Column<int>(type: "int", nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    PorsiyonBoyuId = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DurumId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siparisler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Siparisler_DurumReferanslari_DurumId",
                        column: x => x.DurumId,
                        principalTable: "DurumReferanslari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Siparisler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Siparisler_PorsiyonBoylari_PorsiyonBoyuId",
                        column: x => x.PorsiyonBoyuId,
                        principalTable: "PorsiyonBoylari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Siparisler_TatliKayitlari_TatliKaydiId",
                        column: x => x.TatliKaydiId,
                        principalTable: "TatliKayitlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_DurumId",
                table: "Siparisler",
                column: "DurumId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_KullaniciId",
                table: "Siparisler",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_PorsiyonBoyuId",
                table: "Siparisler",
                column: "PorsiyonBoyuId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_TatliKaydiId",
                table: "Siparisler",
                column: "TatliKaydiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Siparisler");
        }
    }
}
