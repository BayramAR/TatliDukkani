using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TatliDukkaniMvc.Migrations
{
    /// <inheritdoc />
    public partial class TatliAdminNotuEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminNotu",
                table: "TatliKayitlari",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminNotu",
                table: "TatliKayitlari");
        }
    }
}
