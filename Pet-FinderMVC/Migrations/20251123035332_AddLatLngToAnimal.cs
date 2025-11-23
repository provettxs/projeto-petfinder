using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace petfinder.Migrations
{
    /// <inheritdoc />
    public partial class AddLatLngToAnimal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "Animais",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "Animais",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Animais");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Animais");
        }
    }
}
