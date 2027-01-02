using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonogateApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class MonstersWisdomRemaneTypoo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "wissom",
                table: "monster",
                newName: "wisdom");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "wisdom",
                table: "monster",
                newName: "wissom");
        }
    }
}
