using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonogateApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCharacterCredits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "credits",
                table: "character",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "credits",
                table: "character");
        }
    }
}
