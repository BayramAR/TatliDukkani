using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TatliDukkaniMvc.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DurumReferanslari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DurumAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DurumReferanslari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PorsiyonBoylari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BoyAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PorsiyonBoylari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RolAdi = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TatliKategorileri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TatliKategorileri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SifreHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Roller_RolId",
                        column: x => x.RolId,
                        principalTable: "Roller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TatliKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TatliAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fiyat = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DurumId = table.Column<int>(type: "int", nullable: false),
                    TatliKategorisiId = table.Column<int>(type: "int", nullable: false),
                    PorsiyonBoyuId = table.Column<int>(type: "int", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TatliKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TatliKayitlari_DurumReferanslari_DurumId",
                        column: x => x.DurumId,
                        principalTable: "DurumReferanslari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TatliKayitlari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TatliKayitlari_PorsiyonBoylari_PorsiyonBoyuId",
                        column: x => x.PorsiyonBoyuId,
                        principalTable: "PorsiyonBoylari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TatliKayitlari_TatliKategorileri_TatliKategorisiId",
                        column: x => x.TatliKategorisiId,
                        principalTable: "TatliKategorileri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "DurumReferanslari",
                columns: new[] { "Id", "Aciklama", "DurumAdi" },
                values: new object[,]
                {
                    { 1, "Yeni oluşturuldu, onay bekliyor.", "Beklemede" },
                    { 2, "Yönetici tarafından inceleniyor.", "İnceleniyor" },
                    { 3, "Onaylandı ve aktif.", "Onaylandı" },
                    { 4, "Uygun bulunmadığı için reddedildi.", "Reddedildi" }
                });

            migrationBuilder.InsertData(
                table: "PorsiyonBoylari",
                columns: new[] { "Id", "AktifMi", "BoyAdi" },
                values: new object[,]
                {
                    { 1, true, "Tek Porsiyon" },
                    { 2, true, "2 Kişilik" },
                    { 3, true, "Tepsi / Aile" }
                });

            migrationBuilder.InsertData(
                table: "Roller",
                columns: new[] { "Id", "RolAdi" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Uye" }
                });

            migrationBuilder.InsertData(
                table: "TatliKategorileri",
                columns: new[] { "Id", "AktifMi", "KategoriAdi" },
                values: new object[,]
                {
                    { 1, true, "Sütlü Tatlılar" },
                    { 2, true, "Şerbetli Tatlılar" },
                    { 3, true, "Pastalar & Kekler" }
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "AdSoyad", "Eposta", "RolId", "SifreHash" },
                values: new object[] { 1, "Dükkan Yöneticisi", "admin@tatlidukkani.local", 1, "AQAAAAIAAYagAAAAEJH7k7m2k8m4v9x2z1c5b7n3q8w0e4r6t2y9u1i3o5p7a9s2d4f6g8h0j2k4l6==" });

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_Eposta",
                table: "Kullanicilar",
                column: "Eposta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_RolId",
                table: "Kullanicilar",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_Roller_RolAdi",
                table: "Roller",
                column: "RolAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TatliKayitlari_DurumId",
                table: "TatliKayitlari",
                column: "DurumId");

            migrationBuilder.CreateIndex(
                name: "IX_TatliKayitlari_OlusturanKullaniciId",
                table: "TatliKayitlari",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TatliKayitlari_PorsiyonBoyuId",
                table: "TatliKayitlari",
                column: "PorsiyonBoyuId");

            migrationBuilder.CreateIndex(
                name: "IX_TatliKayitlari_TatliKategorisiId",
                table: "TatliKayitlari",
                column: "TatliKategorisiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TatliKayitlari");

            migrationBuilder.DropTable(
                name: "DurumReferanslari");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "PorsiyonBoylari");

            migrationBuilder.DropTable(
                name: "TatliKategorileri");

            migrationBuilder.DropTable(
                name: "Roller");
        }
    }
}
