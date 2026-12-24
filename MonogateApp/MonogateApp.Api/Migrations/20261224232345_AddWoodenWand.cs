using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonogateApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddWoodenWand : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "card",
                columns: new[] { "id", "action_cost", "card_type", "description", "image_path", "max_range_meters", "name", "on_hit_bonus", "range_meters", "usage_limit", "weapon_range", "weapon_type" },
                values: new object[] { 14, "None", "Weapon", "Wielding this wand adds its On-Hit Bonus to casting spells.", "images/cards/wooden_wand.png", null, "Wooden Wand", "+1", null, "Unlimited", null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 14);
        }
    }
}
