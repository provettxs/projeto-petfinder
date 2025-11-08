using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace petfinder.Migrations
{
    /// <inheritdoc />
    public partial class CorrirgirImagemUpload : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Foto",
                table: "Animais",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Foto",
                table: "Animais");
        }
    }
}
