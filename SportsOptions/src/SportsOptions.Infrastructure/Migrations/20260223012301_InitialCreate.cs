using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SportsOptions.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "collection_configs",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    data_regime = table.Column<string>(type: "text", nullable: false),
                    poll_interval_sec = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    start_offset_sec = table.Column<int>(type: "integer", nullable: true),
                    stop_offset_sec = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_collection_configs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sports",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    short_name = table.Column<string>(type: "text", nullable: false),
                    current_season = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sports", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "teams",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sport_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    abbreviation = table.Column<string>(type: "text", nullable: false),
                    city = table.Column<string>(type: "text", nullable: true),
                    external_ids = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teams", x => x.id);
                    table.ForeignKey(
                        name: "FK_teams_sports_sport_id",
                        column: x => x.sport_id,
                        principalTable: "sports",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "events",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sport_id = table.Column<int>(type: "integer", nullable: false),
                    kalshi_event_ticker = table.Column<string>(type: "text", nullable: true),
                    kalshi_series = table.Column<string>(type: "text", nullable: true),
                    title = table.Column<string>(type: "text", nullable: false),
                    event_type = table.Column<string>(type: "text", nullable: false),
                    data_regime = table.Column<string>(type: "text", nullable: false),
                    season = table.Column<string>(type: "text", nullable: true),
                    home_team_id = table.Column<int>(type: "integer", nullable: true),
                    away_team_id = table.Column<int>(type: "integer", nullable: true),
                    scheduled_start = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    scheduled_end = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    market_open_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    market_close_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "NotYetOpen"),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_events", x => x.id);
                    table.ForeignKey(
                        name: "FK_events_sports_sport_id",
                        column: x => x.sport_id,
                        principalTable: "sports",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_events_teams_away_team_id",
                        column: x => x.away_team_id,
                        principalTable: "teams",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_events_teams_home_team_id",
                        column: x => x.home_team_id,
                        principalTable: "teams",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "players",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sport_id = table.Column<int>(type: "integer", nullable: false),
                    team_id = table.Column<int>(type: "integer", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    position = table.Column<string>(type: "text", nullable: true),
                    external_ids = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'"),
                    active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_players", x => x.id);
                    table.ForeignKey(
                        name: "FK_players_sports_sport_id",
                        column: x => x.sport_id,
                        principalTable: "sports",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_players_teams_team_id",
                        column: x => x.team_id,
                        principalTable: "teams",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "information_events",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    event_id = table.Column<int>(type: "integer", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    info_type = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    severity = table.Column<string>(type: "text", nullable: true),
                    home_score = table.Column<int>(type: "integer", nullable: true),
                    away_score = table.Column<int>(type: "integer", nullable: true),
                    game_clock = table.Column<string>(type: "text", nullable: true),
                    period = table.Column<int>(type: "integer", nullable: true),
                    source = table.Column<string>(type: "text", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: true),
                    player_id = table.Column<int>(type: "integer", nullable: true),
                    team_id = table.Column<int>(type: "integer", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_information_events", x => x.id);
                    table.ForeignKey(
                        name: "FK_information_events_events_event_id",
                        column: x => x.event_id,
                        principalTable: "events",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_information_events_players_player_id",
                        column: x => x.player_id,
                        principalTable: "players",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_information_events_teams_team_id",
                        column: x => x.team_id,
                        principalTable: "teams",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "markets",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    event_id = table.Column<int>(type: "integer", nullable: false),
                    kalshi_ticker = table.Column<string>(type: "text", nullable: true),
                    kalshi_market_id = table.Column<string>(type: "text", nullable: true),
                    market_type = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    subtitle = table.Column<string>(type: "text", nullable: true),
                    threshold = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    threshold_unit = table.Column<string>(type: "text", nullable: true),
                    player_id = table.Column<int>(type: "integer", nullable: true),
                    stat_type = table.Column<string>(type: "text", nullable: true),
                    team_id = table.Column<int>(type: "integer", nullable: true),
                    yes_ask = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_bid = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    no_ask = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    no_bid = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    last_price = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    volume = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    open_interest = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "NotYetOpen"),
                    settled_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    settlement_value = table.Column<short>(type: "smallint", nullable: true),
                    open_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    close_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    expiration_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_markets", x => x.id);
                    table.ForeignKey(
                        name: "FK_markets_events_event_id",
                        column: x => x.event_id,
                        principalTable: "events",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_markets_players_player_id",
                        column: x => x.player_id,
                        principalTable: "players",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_markets_teams_team_id",
                        column: x => x.team_id,
                        principalTable: "teams",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "jump_detections",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    market_id = table.Column<int>(type: "integer", nullable: false),
                    detected_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    jump_size = table.Column<decimal>(type: "numeric(6,4)", precision: 6, scale: 4, nullable: false),
                    pre_jump_price = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    post_jump_price = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    logit_jump_size = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: true),
                    method = table.Column<string>(type: "text", nullable: false),
                    test_statistic = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: true),
                    p_value = table.Column<decimal>(type: "numeric(8,6)", precision: 8, scale: 6, nullable: true),
                    info_event_id = table.Column<int>(type: "integer", nullable: true),
                    time_to_info_sec = table.Column<int>(type: "integer", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jump_detections", x => x.id);
                    table.ForeignKey(
                        name: "FK_jump_detections_information_events_info_event_id",
                        column: x => x.info_event_id,
                        principalTable: "information_events",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_jump_detections_markets_market_id",
                        column: x => x.market_id,
                        principalTable: "markets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "market_snapshots",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    market_id = table.Column<int>(type: "integer", nullable: false),
                    captured_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    yes_ask = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    yes_bid = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    no_ask = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    no_bid = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    mid_price = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    spread = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    volume = table.Column<int>(type: "integer", nullable: true),
                    volume_delta = table.Column<int>(type: "integer", nullable: true),
                    open_interest = table.Column<int>(type: "integer", nullable: true),
                    data_regime = table.Column<string>(type: "text", nullable: true),
                    logit_mid = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: true),
                    time_to_expiry_sec = table.Column<int>(type: "integer", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_market_snapshots", x => x.id);
                    table.ForeignKey(
                        name: "FK_market_snapshots_markets_market_id",
                        column: x => x.market_id,
                        principalTable: "markets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "model_fits",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    market_id = table.Column<int>(type: "integer", nullable: true),
                    model_name = table.Column<string>(type: "text", nullable: false),
                    model_version = table.Column<string>(type: "text", nullable: true),
                    parameters = table.Column<string>(type: "jsonb", nullable: false),
                    log_likelihood = table.Column<decimal>(type: "numeric(12,4)", precision: 12, scale: 4, nullable: true),
                    aic = table.Column<decimal>(type: "numeric(12,4)", precision: 12, scale: 4, nullable: true),
                    bic = table.Column<decimal>(type: "numeric(12,4)", precision: 12, scale: 4, nullable: true),
                    n_observations = table.Column<int>(type: "integer", nullable: true),
                    residual_stats = table.Column<string>(type: "jsonb", nullable: true),
                    fit_start = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    fit_end = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    data_regime = table.Column<string>(type: "text", nullable: true),
                    sport_code = table.Column<string>(type: "text", nullable: true),
                    market_type_filter = table.Column<string>(type: "text", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_model_fits", x => x.id);
                    table.ForeignKey(
                        name: "FK_model_fits_markets_market_id",
                        column: x => x.market_id,
                        principalTable: "markets",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "orderbook_snapshots",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    market_id = table.Column<int>(type: "integer", nullable: false),
                    captured_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    bids = table.Column<string>(type: "jsonb", nullable: false),
                    asks = table.Column<string>(type: "jsonb", nullable: false),
                    bid_depth = table.Column<int>(type: "integer", nullable: true),
                    ask_depth = table.Column<int>(type: "integer", nullable: true),
                    weighted_mid = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orderbook_snapshots", x => x.id);
                    table.ForeignKey(
                        name: "FK_orderbook_snapshots_markets_market_id",
                        column: x => x.market_id,
                        principalTable: "markets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "probability_paths",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    market_id = table.Column<int>(type: "integer", nullable: false),
                    t = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    tau = table.Column<decimal>(type: "numeric(12,6)", precision: 12, scale: 6, nullable: true),
                    tau_fraction = table.Column<decimal>(type: "numeric(8,6)", precision: 8, scale: 6, nullable: true),
                    p = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false),
                    logit_p = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: true),
                    log_odds = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: true),
                    dp = table.Column<decimal>(type: "numeric(6,4)", precision: 6, scale: 4, nullable: true),
                    dp_squared = table.Column<decimal>(type: "numeric(8,6)", precision: 8, scale: 6, nullable: true),
                    d_logit = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: true),
                    realized_vol_20 = table.Column<decimal>(type: "numeric(8,6)", precision: 8, scale: 6, nullable: true),
                    realized_vol_50 = table.Column<decimal>(type: "numeric(8,6)", precision: 8, scale: 6, nullable: true),
                    data_regime = table.Column<string>(type: "text", nullable: true),
                    resample_interval = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_probability_paths", x => x.id);
                    table.ForeignKey(
                        name: "FK_probability_paths_markets_market_id",
                        column: x => x.market_id,
                        principalTable: "markets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trades",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    market_id = table.Column<int>(type: "integer", nullable: false),
                    kalshi_trade_id = table.Column<string>(type: "text", nullable: true),
                    traded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    price = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false),
                    count = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    side = table.Column<string>(type: "text", nullable: true),
                    taker_side = table.Column<string>(type: "text", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trades", x => x.id);
                    table.ForeignKey(
                        name: "FK_trades_markets_market_id",
                        column: x => x.market_id,
                        principalTable: "markets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_collection_configs_data_regime",
                table: "collection_configs",
                column: "data_regime",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_events_kalshi",
                table: "events",
                column: "kalshi_event_ticker",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_events_regime",
                table: "events",
                column: "data_regime");

            migrationBuilder.CreateIndex(
                name: "idx_events_scheduled",
                table: "events",
                column: "scheduled_start");

            migrationBuilder.CreateIndex(
                name: "idx_events_sport",
                table: "events",
                column: "sport_id");

            migrationBuilder.CreateIndex(
                name: "idx_events_status",
                table: "events",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_events_away_team_id",
                table: "events",
                column: "away_team_id");

            migrationBuilder.CreateIndex(
                name: "IX_events_home_team_id",
                table: "events",
                column: "home_team_id");

            migrationBuilder.CreateIndex(
                name: "idx_info_events_event",
                table: "information_events",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "idx_info_events_player",
                table: "information_events",
                column: "player_id");

            migrationBuilder.CreateIndex(
                name: "idx_info_events_time",
                table: "information_events",
                column: "occurred_at");

            migrationBuilder.CreateIndex(
                name: "idx_info_events_type",
                table: "information_events",
                column: "info_type");

            migrationBuilder.CreateIndex(
                name: "IX_information_events_team_id",
                table: "information_events",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "idx_jumps_market",
                table: "jump_detections",
                columns: new[] { "market_id", "detected_at" });

            migrationBuilder.CreateIndex(
                name: "idx_jumps_method",
                table: "jump_detections",
                column: "method");

            migrationBuilder.CreateIndex(
                name: "IX_jump_detections_info_event_id",
                table: "jump_detections",
                column: "info_event_id");

            migrationBuilder.CreateIndex(
                name: "idx_snapshots_time",
                table: "market_snapshots",
                column: "captured_at");

            migrationBuilder.CreateIndex(
                name: "idx_snapshots_unique",
                table: "market_snapshots",
                columns: new[] { "market_id", "captured_at" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_markets_event",
                table: "markets",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "idx_markets_kalshi",
                table: "markets",
                column: "kalshi_ticker",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_markets_player",
                table: "markets",
                column: "player_id");

            migrationBuilder.CreateIndex(
                name: "idx_markets_status",
                table: "markets",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_markets_team",
                table: "markets",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "idx_markets_type",
                table: "markets",
                column: "market_type");

            migrationBuilder.CreateIndex(
                name: "idx_model_fits_market",
                table: "model_fits",
                column: "market_id");

            migrationBuilder.CreateIndex(
                name: "idx_model_fits_model",
                table: "model_fits",
                column: "model_name");

            migrationBuilder.CreateIndex(
                name: "idx_orderbook_market_time",
                table: "orderbook_snapshots",
                columns: new[] { "market_id", "captured_at" });

            migrationBuilder.CreateIndex(
                name: "idx_players_sport",
                table: "players",
                column: "sport_id");

            migrationBuilder.CreateIndex(
                name: "idx_players_team",
                table: "players",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "idx_paths_market",
                table: "probability_paths",
                columns: new[] { "market_id", "t" });

            migrationBuilder.CreateIndex(
                name: "IX_probability_paths_market_id_t_resample_interval",
                table: "probability_paths",
                columns: new[] { "market_id", "t", "resample_interval" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sports_code",
                table: "sports",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_teams_sport_id_abbreviation",
                table: "teams",
                columns: new[] { "sport_id", "abbreviation" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_trades_market_time",
                table: "trades",
                columns: new[] { "market_id", "traded_at" });

            migrationBuilder.CreateIndex(
                name: "idx_trades_time",
                table: "trades",
                column: "traded_at");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "collection_configs");

            migrationBuilder.DropTable(
                name: "jump_detections");

            migrationBuilder.DropTable(
                name: "market_snapshots");

            migrationBuilder.DropTable(
                name: "model_fits");

            migrationBuilder.DropTable(
                name: "orderbook_snapshots");

            migrationBuilder.DropTable(
                name: "probability_paths");

            migrationBuilder.DropTable(
                name: "trades");

            migrationBuilder.DropTable(
                name: "information_events");

            migrationBuilder.DropTable(
                name: "markets");

            migrationBuilder.DropTable(
                name: "events");

            migrationBuilder.DropTable(
                name: "players");

            migrationBuilder.DropTable(
                name: "teams");

            migrationBuilder.DropTable(
                name: "sports");
        }
    }
}
