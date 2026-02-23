using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsOptions.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPipelineTrackingColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "candlesticks_backfilled",
                table: "markets",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "last_polled_at",
                table: "markets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "probability_paths_built",
                table: "markets",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "idx_markets_backfill_status",
                table: "markets",
                columns: new[] { "status", "candlesticks_backfilled" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_markets_backfill_status",
                table: "markets");

            migrationBuilder.DropColumn(
                name: "candlesticks_backfilled",
                table: "markets");

            migrationBuilder.DropColumn(
                name: "last_polled_at",
                table: "markets");

            migrationBuilder.DropColumn(
                name: "probability_paths_built",
                table: "markets");
        }
    }
}
