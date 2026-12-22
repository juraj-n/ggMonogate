using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MonogateApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedCards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "card",
                columns: new[] { "id", "action_cost", "card_type", "description", "image_path", "name", "usage_limit" },
                values: new object[,]
                {
                    { 1, "None", "Trait", "You can see in the dark as if it were dim light, in shades of gray.", null, "Darkvision", "Unlimited" },
                    { 2, "None", "Trait", "You have advantage against charm or sleep magic.", null, "Clear Mind", "Unlimited" },
                    { 3, "BonusAction", "Trait", "Regain 1d6 + level HP.", null, "Second Wind", "ShortRest" },
                    { 4, "None", "Trait", "Toxins and venoms hold no power over you. You advantage agains poison effects.", null, "Venomproof", "Unlimited" }
                });

            migrationBuilder.InsertData(
                table: "card",
                columns: new[] { "id", "action_cost", "armor_class_modifier", "armor_type", "card_type", "description", "image_path", "material", "name", "usage_limit" },
                values: new object[,]
                {
                    { 5, "None", 2, "Light", "Armor", "", null, "Leather", "Leather Armor", "Unlimited" },
                    { 6, "None", 4, "Medium", "Armor", "", null, "Metals", "Scale Mail Armor", "Unlimited" },
                    { 7, "None", 6, "Heavy", "Armor", "", null, "Metals", "Plate Armor", "Unlimited" }
                });

            migrationBuilder.InsertData(
                table: "card",
                columns: new[] { "id", "action_cost", "card_type", "description", "image_path", "max_range_meters", "name", "on_hit_bonus", "range_meters", "usage_limit", "weapon_range", "weapon_type" },
                values: new object[,]
                {
                    { 8, "Action", "Weapon", "Deals 1d6 slashing damage.", null, null, "Short Sword", "STR; +1", null, "Unlimited", "Melee", "Simple" },
                    { 9, "Action", "Weapon", "Deals 1d6 piercing damage.", null, 10, "Short Bow", "AGL; +1", 5, "Unlimited", "Ranged", "Simple" }
                });

            migrationBuilder.InsertData(
                table: "card",
                columns: new[] { "id", "action_cost", "card_type", "casting_time_rounds", "description", "duration_rounds", "image_path", "mana_cost", "name", "on_hit_bonus", "range_text", "usage_limit" },
                values: new object[,]
                {
                    { 10, "Action", "Spell", 1, "Deals 2d6 fire damage.", 0, null, 1, "Fire Bolt", "WIS", null, "Unlimited" },
                    { 11, "Action", "Spell", 20, "Ritual. If it succeeds, you sense magic around you.", 300, null, 0, "Detect Magic", null, null, "Unlimited" }
                });

            migrationBuilder.InsertData(
                table: "card",
                columns: new[] { "id", "action_cost", "card_type", "description", "image_path", "name", "usage_limit" },
                values: new object[,]
                {
                    { 12, "BonusAction", "Consumable", "Heals 1d4 + level HP.", null, "Small Health Potion", "SingleTime" },
                    { 13, "BonusAction", "Consumable", "Heals 1d6 + level HP.", null, "Medium Health Potion", "SingleTime" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "card",
                keyColumn: "id",
                keyValue: 13);
        }
    }
}
