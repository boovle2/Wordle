using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wordle.Migrations
{
    /// <inheritdoc />
    public partial class nieuweWoorden : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "letters",
                table: "GameWords",
                newName: "Letters");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "GameWords",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Letters",
                table: "GameWords",
                newName: "letters");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "GameWords",
                newName: "id");
        }
    }
}
