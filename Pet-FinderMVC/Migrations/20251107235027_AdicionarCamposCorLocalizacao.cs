using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace petfinder.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarCamposCorLocalizacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cor",
                table: "Animais",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataDesaparecimento",
                table: "Animais",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UltimaLocalizacao",
                table: "Animais",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cor",
                table: "Animais");

            migrationBuilder.DropColumn(
                name: "DataDesaparecimento",
                table: "Animais");

            migrationBuilder.DropColumn(
                name: "UltimaLocalizacao",
                table: "Animais");
        }
    }
}
