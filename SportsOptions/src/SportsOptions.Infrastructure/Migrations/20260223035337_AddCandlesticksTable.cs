using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SportsOptions.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCandlesticksTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "candlesticks",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    market_id = table.Column<int>(type: "integer", nullable: false),
                    period_end = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    interval_minutes = table.Column<int>(type: "integer", nullable: false),
                    price_open = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    price_high = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    price_low = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    price_close = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_ask_open = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_ask_high = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_ask_low = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_ask_close = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_bid_open = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_bid_high = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_bid_low = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_bid_close = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    volume = table.Column<int>(type: "integer", nullable: true),
                    open_interest = table.Column<int>(type: "integer", nullable: true),
                    data_regime = table.Column<string>(type: "text", nullable: true),
                    time_to_expiry_sec = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_candlesticks", x => x.id);
                    table.ForeignKey(
                        name: "FK_candlesticks_markets_market_id",
                        column: x => x.market_id,
                        principalTable: "markets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_candlesticks_market",
                table: "candlesticks",
                column: "market_id");

            migrationBuilder.CreateIndex(
                name: "idx_candlesticks_unique",
                table: "candlesticks",
                columns: new[] { "market_id", "period_end", "interval_minutes" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "candlesticks");
        }
    }
}
