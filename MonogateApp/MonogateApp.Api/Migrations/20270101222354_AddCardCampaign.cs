using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MonogateApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCardCampaign : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_card_name",
                table: "card");

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "card",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'1000', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<int>(
                name: "campaign_id",
                table: "card",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 1,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 2,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 3,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "campaign_id", "description" },
                values: new object[] { null, "Toxins and venoms hold no power over you. You have advantage against poison effects." });

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 5,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 6,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 7,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 8,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 9,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 10,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 11,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 12,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 13,
                column: "campaign_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 14,
                column: "campaign_id",
                value: null);

            migrationBuilder.CreateIndex(
                name: "ix_card_campaign_id_name",
                table: "card",
                columns: new[] { "campaign_id", "name" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.AddForeignKey(
                name: "fk_card_campaigns_campaign_id",
                table: "card",
                column: "campaign_id",
                principalTable: "campaign",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_card_campaigns_campaign_id",
                table: "card");

            migrationBuilder.DropIndex(
                name: "ix_card_campaign_id_name",
                table: "card");

            migrationBuilder.DropColumn(
                name: "campaign_id",
                table: "card");

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "card",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'1000', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.UpdateData(
                table: "card",
                keyColumn: "id",
                keyValue: 4,
                column: "description",
                value: "Toxins and venoms hold no power over you. You advantage agains poison effects.");

            migrationBuilder.CreateIndex(
                name: "ix_card_name",
                table: "card",
                column: "name",
                unique: true);
        }
    }
}
