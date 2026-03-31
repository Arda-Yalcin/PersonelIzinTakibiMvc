using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonelIzinTakibi.Migrations
{
    /// <inheritdoc />
    public partial class arda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Foto",
                table: "IzinTakibiler",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "izin",
                table: "IzinTakibiler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Foto",
                table: "IzinTakibiler");

            migrationBuilder.DropColumn(
                name: "izin",
                table: "IzinTakibiler");
        }
    }
}
