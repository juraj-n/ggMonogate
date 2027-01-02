using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonogateApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class ChangeArmorCardFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "material",
                table: "card");

            migrationBuilder.AlterColumn<string>(
                name: "armor_class_modifier",
                table: "card",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "armor_class_modifier", "description" },
                values: new object[] { "+2", "Leather" });

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "armor_class_modifier", "description" },
                values: new object[] { "+4", "Metals" });

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "armor_class_modifier", "description" },
                values: new object[] { "+6", "Metals" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "armor_class_modifier",
                table: "card",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "material",
                table: "card",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "armor_class_modifier", "description", "material" },
                values: new object[] { 2, "", "Leather" });

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "armor_class_modifier", "description", "material" },
                values: new object[] { 4, "", "Metals" });

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "armor_class_modifier", "description", "material" },
                values: new object[] { 6, "", "Metals" });
        }
    }
}
