using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MonogateApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "card",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    action_cost = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    usage_limit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    image_path = table.Column<string>(type: "text", nullable: true),
                    card_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    armor_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    material = table.Column<string>(type: "text", nullable: true),
                    armor_class_modifier = table.Column<int>(type: "integer", nullable: true),
                    mana_cost = table.Column<int>(type: "integer", nullable: true),
                    casting_time_rounds = table.Column<int>(type: "integer", nullable: true),
                    duration_rounds = table.Column<int>(type: "integer", nullable: true),
                    on_hit_bonus = table.Column<string>(type: "text", nullable: true),
                    range_text = table.Column<string>(type: "text", nullable: true),
                    weapon_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    weapon_range = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    range_meters = table.Column<int>(type: "integer", nullable: true),
                    max_range_meters = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_card", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_card_name",
                table: "card",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "card");
        }
    }
}
