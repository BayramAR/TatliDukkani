using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TatliDukkaniMvc.Migrations
{
    /// <inheritdoc />
    public partial class SoftDeleteEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "TatliKayitlari",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TatliKayitlari",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Siparisler",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Siparisler",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "TatliKayitlari");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TatliKayitlari");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Siparisler");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Siparisler");
        }
    }
}
