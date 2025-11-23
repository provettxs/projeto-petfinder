using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace petfinder.Migrations
{
    /// <inheritdoc />
    public partial class AddLocalizacaoToAnimal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DataRegistro",
                table: "Localizacoes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "LocalizacaoId",
                table: "Animais",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Animais_LocalizacaoId",
                table: "Animais",
                column: "LocalizacaoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Animais_Localizacoes_LocalizacaoId",
                table: "Animais",
                column: "LocalizacaoId",
                principalTable: "Localizacoes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animais_Localizacoes_LocalizacaoId",
                table: "Animais");

            migrationBuilder.DropIndex(
                name: "IX_Animais_LocalizacaoId",
                table: "Animais");

            migrationBuilder.DropColumn(
                name: "DataRegistro",
                table: "Localizacoes");

            migrationBuilder.DropColumn(
                name: "LocalizacaoId",
                table: "Animais");
        }
    }
}
