# SportsOptions Database Schema

## Overview

This schema captures prediction market probability paths across multiple sports, market types, and time horizons. It supports four data regimes:

1. **Single-game pre-game** — lines moving hours/days before tipoff
2. **Single-game live/in-play** — rapid updates during the game
3. **Futures** — long-term markets (conference winners, championships)
4. **Player props** — individual player performance markets

The schema prioritizes time-series analysis of probability paths for fitting stochastic models.

**This is a living document — will evolve as we learn more about the data.**

**Implementation status:** All 14 tables + 4 enums fully implemented in EF Core 9 with Npgsql. Migrations auto-apply on pipeline startup. Schema deployed to local PostgreSQL (`sportsoptions` database). Bulk insert for `market_snapshots`, `candlesticks`, and `probability_paths` uses Npgsql binary COPY with temp table staging + ON CONFLICT DO NOTHING for idempotency.

---

## Relationship Diagram

```
Sport
  ├── Team (many)
  └── Player (many)

Event
  ├── belongs to Sport
  ├── references Team (home/away, for single-game)
  ├── has many Markets
  └── has many InformationEvents

Market
  ├── belongs to Event
  ├── has many Snapshots          (live poll time-series)
  ├── has many Candlesticks       (historical OHLC from Kalshi API)
  ├── has many Trades             (individual fills)
  ├── has many OrderbookSnapshots (depth of book)
  └── has one Settlement

CollectionConfig
  └── defines polling behavior per DataRegime
```

---

## SQL DDL

### Enums

```sql
-- What sport
CREATE TYPE sport_type AS ENUM ('nba', 'nfl', 'mlb', 'nhl', 'soccer', 'other');

-- What kind of bet
CREATE TYPE market_type AS ENUM (
    'moneyline',        -- who wins
    'spread',           -- point spread
    'total',            -- over/under total points
    'player_prop',      -- individual player stat line
    'futures_champion', -- who wins the championship
    'futures_conference', -- who wins the conference
    'futures_division', -- who wins the division
    'futures_award',    -- MVP, ROY, etc.
    'other'
);

-- Data collection regime — determines polling frequency and analysis approach
CREATE TYPE data_regime AS ENUM (
    'pre_game',   -- hours/days before game, moderate frequency
    'live',       -- during the game, high frequency
    'futures',    -- weeks/months out, low frequency
    'player_prop' -- can be pre-game or live, varies
);

-- Market status
CREATE TYPE market_status AS ENUM (
    'not_yet_open', -- scheduled but not trading
    'open',         -- actively trading
    'closed',       -- trading ended, awaiting settlement
    'settled'       -- final outcome determined
);
```

### Core Reference Tables

```sql
-- ============================================================
-- SPORTS
-- ============================================================
CREATE TABLE sports (
    id              SERIAL PRIMARY KEY,
    code            sport_type NOT NULL UNIQUE,
    name            TEXT NOT NULL,           -- "National Basketball Association"
    short_name      TEXT NOT NULL,           -- "NBA"
    current_season  TEXT,                    -- "2025-26"
    created_at      TIMESTAMPTZ NOT NULL DEFAULT now()
);

-- ============================================================
-- TEAMS
-- ============================================================
CREATE TABLE teams (
    id              SERIAL PRIMARY KEY,
    sport_id        INT NOT NULL REFERENCES sports(id),
    name            TEXT NOT NULL,           -- "Los Angeles Lakers"
    abbreviation    TEXT NOT NULL,           -- "LAL"
    city            TEXT,                    -- "Los Angeles"
    external_ids    JSONB DEFAULT '{}',      -- {"nba_api": "1610612747", "kalshi": "LAL"}
    created_at      TIMESTAMPTZ NOT NULL DEFAULT now(),
    UNIQUE (sport_id, abbreviation)
);

-- ============================================================
-- PLAYERS
-- ============================================================
CREATE TABLE players (
    id              SERIAL PRIMARY KEY,
    sport_id        INT NOT NULL REFERENCES sports(id),
    team_id         INT REFERENCES teams(id),  -- nullable: free agents, or futures
    name            TEXT NOT NULL,
    position        TEXT,                     -- "PG", "SF", etc.
    external_ids    JSONB DEFAULT '{}',       -- {"nba_api": "12345", "kalshi": "luka-doncic"}
    active          BOOLEAN NOT NULL DEFAULT true,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX idx_players_sport ON players(sport_id);
CREATE INDEX idx_players_team ON players(team_id);
```

### Events and Markets

```sql
-- ============================================================
-- EVENTS
-- The top-level container: a game, a season-long future, etc.
-- ============================================================
CREATE TABLE events (
    id                  SERIAL PRIMARY KEY,
    sport_id            INT NOT NULL REFERENCES sports(id),

    -- Kalshi identifiers
    kalshi_event_ticker TEXT UNIQUE,          -- e.g. "KXNBA-2026-02-23-LAL-BOS"
    kalshi_series       TEXT,                 -- e.g. "KXNBAPTS", "KXNBASPREAD"

    -- Event metadata
    title               TEXT NOT NULL,        -- "Lakers vs Celtics" or "NBA Finals 2026 Winner"
    event_type          TEXT NOT NULL,        -- "single_game", "futures", "tournament"
    data_regime         data_regime NOT NULL,
    season              TEXT,                 -- "2025-26"

    -- Teams (for single-game events)
    home_team_id        INT REFERENCES teams(id),
    away_team_id        INT REFERENCES teams(id),

    -- Timing
    scheduled_start     TIMESTAMPTZ,          -- game start time (null for long-running futures)
    scheduled_end       TIMESTAMPTZ,          -- expected end time
    market_open_time    TIMESTAMPTZ,          -- when Kalshi opens the market
    market_close_time   TIMESTAMPTZ,          -- when trading ends

    -- Status
    status              market_status NOT NULL DEFAULT 'not_yet_open',

    -- Extra metadata (flexible)
    metadata            JSONB DEFAULT '{}',   -- venue, broadcast, etc.

    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX idx_events_sport ON events(sport_id);
CREATE INDEX idx_events_status ON events(status);
CREATE INDEX idx_events_scheduled ON events(scheduled_start);
CREATE INDEX idx_events_kalshi ON events(kalshi_event_ticker);
CREATE INDEX idx_events_regime ON events(data_regime);

-- ============================================================
-- MARKETS
-- Each tradeable contract within an event.
-- e.g. "Lakers -5.5", "Over 215.5", "LeBron 25+ points"
-- ============================================================
CREATE TABLE markets (
    id                  SERIAL PRIMARY KEY,
    event_id            INT NOT NULL REFERENCES events(id),

    -- Kalshi identifiers
    kalshi_ticker       TEXT UNIQUE,          -- the specific market ticker
    kalshi_market_id    TEXT,                 -- Kalshi's internal market ID

    -- Market definition
    market_type         market_type NOT NULL,
    title               TEXT NOT NULL,        -- "Lakers to cover -5.5"
    subtitle            TEXT,                 -- additional description

    -- Threshold / strike (the key number for the bet)
    threshold           DECIMAL(10,2),        -- -5.5, 215.5, 25.5, etc.
    threshold_unit      TEXT,                 -- "points", "yards", "goals"

    -- For player props
    player_id           INT REFERENCES players(id),
    stat_type           TEXT,                 -- "points", "rebounds", "passing_yards"

    -- For spreads
    team_id             INT REFERENCES teams(id),  -- which team the spread is for

    -- Market parameters
    yes_ask             DECIMAL(5,4),         -- current ask for YES (i.e., the probability)
    yes_bid             DECIMAL(5,4),         -- current bid for YES
    no_ask              DECIMAL(5,4),
    no_bid              DECIMAL(5,4),
    last_price          DECIMAL(5,4),
    volume              INT DEFAULT 0,
    open_interest        INT DEFAULT 0,

    -- Status
    status              market_status NOT NULL DEFAULT 'not_yet_open',

    -- Settlement
    settled_at          TIMESTAMPTZ,
    settlement_value    SMALLINT,             -- 0 or 1 (NULL if not settled)

    -- Timing
    open_time           TIMESTAMPTZ,
    close_time          TIMESTAMPTZ,
    expiration_time     TIMESTAMPTZ,          -- when the contract expires

    -- Pipeline tracking
    candlesticks_backfilled BOOLEAN NOT NULL DEFAULT false, -- skip already-backfilled markets on re-runs
    last_polled_at      TIMESTAMPTZ,          -- when live poller last fetched this market
    probability_paths_built BOOLEAN NOT NULL DEFAULT false,  -- skip already-ETL'd markets

    -- Metadata
    metadata            JSONB DEFAULT '{}',

    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX idx_markets_event ON markets(event_id);
CREATE INDEX idx_markets_type ON markets(market_type);
CREATE INDEX idx_markets_status ON markets(status);
CREATE INDEX idx_markets_player ON markets(player_id);
CREATE INDEX idx_markets_team ON markets(team_id);
CREATE INDEX idx_markets_kalshi ON markets(kalshi_ticker);
CREATE INDEX idx_markets_settlement ON markets(settlement_value) WHERE settlement_value IS NOT NULL;
CREATE INDEX idx_markets_backfill_status ON markets(status, candlesticks_backfilled);
```

### Time-Series Data (The Core)

```sql
-- ============================================================
-- MARKET SNAPSHOTS
-- The primary time-series table. Each row is one observation
-- of a market's state at a point in time.
-- This is the BIG table — will have millions of rows.
-- ============================================================
CREATE TABLE market_snapshots (
    id                  BIGSERIAL PRIMARY KEY,
    market_id           INT NOT NULL REFERENCES markets(id),

    -- Timestamp
    captured_at         TIMESTAMPTZ NOT NULL,

    -- Prices (as probabilities, 0.0000 to 1.0000)
    yes_ask             DECIMAL(5,4),
    yes_bid             DECIMAL(5,4),
    no_ask              DECIMAL(5,4),
    no_bid              DECIMAL(5,4),
    mid_price           DECIMAL(5,4),         -- (yes_bid + yes_ask) / 2
    spread              DECIMAL(5,4),         -- yes_ask - yes_bid

    -- Volume / activity
    volume              INT,                  -- cumulative volume at this point
    volume_delta        INT,                  -- volume since last snapshot
    open_interest       INT,

    -- What regime was this captured under?
    data_regime         data_regime,

    -- Derived (can be computed, but useful to store)
    logit_mid           DECIMAL(8,4),         -- log(mid / (1 - mid))
    time_to_expiry_sec  INT,                  -- seconds until market closes

    -- Metadata
    metadata            JSONB DEFAULT '{}'
);

-- Critical indexes for time-series queries
CREATE INDEX idx_snapshots_market_time ON market_snapshots(market_id, captured_at);
CREATE INDEX idx_snapshots_time ON market_snapshots(captured_at);
CREATE INDEX idx_snapshots_regime ON market_snapshots(data_regime, captured_at);

-- Unique constraint to prevent duplicate snapshots
CREATE UNIQUE INDEX idx_snapshots_unique ON market_snapshots(market_id, captured_at);

-- Partial index for active analysis (non-settled markets)
CREATE INDEX idx_snapshots_recent ON market_snapshots(captured_at DESC)
    WHERE captured_at > now() - INTERVAL '7 days';

-- ============================================================
-- CANDLESTICKS
-- Historical OHLC data from Kalshi candlestick API.
-- Preserves full price/yes_ask/yes_bid OHLC structure.
-- Written by HistoricalBackfillWorker for settled markets.
-- Feeds into ProbabilityPathBuilder ETL.
-- ============================================================
CREATE TABLE candlesticks (
    id                  BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    market_id           INT NOT NULL REFERENCES markets(id),

    -- Time period
    period_end          TIMESTAMPTZ NOT NULL,
    interval_minutes    INT NOT NULL,            -- 1, 5, 15, 60

    -- Price OHLC (probabilities 0.0000–1.0000)
    price_open          DECIMAL(5,4),
    price_high          DECIMAL(5,4),
    price_low           DECIMAL(5,4),
    price_close         DECIMAL(5,4),

    -- Yes Ask OHLC
    yes_ask_open        DECIMAL(5,4),
    yes_ask_high        DECIMAL(5,4),
    yes_ask_low         DECIMAL(5,4),
    yes_ask_close       DECIMAL(5,4),

    -- Yes Bid OHLC
    yes_bid_open        DECIMAL(5,4),
    yes_bid_high        DECIMAL(5,4),
    yes_bid_low         DECIMAL(5,4),
    yes_bid_close       DECIMAL(5,4),

    -- Activity
    volume              INT,
    open_interest       INT,

    -- Context
    data_regime         TEXT,                    -- stored as string (EF convention)
    time_to_expiry_sec  INT
);

CREATE UNIQUE INDEX idx_candlesticks_unique ON candlesticks(market_id, period_end, interval_minutes);
CREATE INDEX idx_candlesticks_market ON candlesticks(market_id);

-- ============================================================
-- TRADES
-- Individual fills / transactions on a market.
-- Finer-grained than snapshots.
-- ============================================================
CREATE TABLE trades (
    id                  BIGSERIAL PRIMARY KEY,
    market_id           INT NOT NULL REFERENCES markets(id),

    -- Kalshi trade identifiers
    kalshi_trade_id     TEXT,

    -- Trade details
    traded_at           TIMESTAMPTZ NOT NULL,
    price               DECIMAL(5,4) NOT NULL,  -- execution price (probability)
    count               INT NOT NULL DEFAULT 1, -- number of contracts
    side                TEXT,                    -- 'yes' or 'no'
    taker_side          TEXT,                    -- 'yes' or 'no' (who crossed the spread)

    metadata            JSONB DEFAULT '{}'
);

CREATE INDEX idx_trades_market_time ON trades(market_id, traded_at);
CREATE INDEX idx_trades_time ON trades(traded_at);

-- ============================================================
-- ORDERBOOK SNAPSHOTS (optional, for depth analysis)
-- Full depth of book at a point in time.
-- ============================================================
CREATE TABLE orderbook_snapshots (
    id                  BIGSERIAL PRIMARY KEY,
    market_id           INT NOT NULL REFERENCES markets(id),
    captured_at         TIMESTAMPTZ NOT NULL,

    -- Store full book as JSONB arrays
    -- e.g. {"yes": [[0.55, 100], [0.54, 200]], "no": [[0.46, 150], [0.45, 300]]}
    bids                JSONB NOT NULL,       -- buy side (yes bids)
    asks                JSONB NOT NULL,       -- sell side (yes asks)

    -- Summary stats
    bid_depth           INT,                  -- total contracts on bid
    ask_depth           INT,                  -- total contracts on ask
    weighted_mid        DECIMAL(5,4),         -- volume-weighted mid price

    metadata            JSONB DEFAULT '{}'
);

CREATE INDEX idx_orderbook_market_time ON orderbook_snapshots(market_id, captured_at);
```

### Information Events (For Jump Detection)

```sql
-- ============================================================
-- INFORMATION EVENTS
-- Discrete information shocks that may cause jumps.
-- Link to events/markets for correlation analysis.
-- ============================================================
CREATE TABLE information_events (
    id                  SERIAL PRIMARY KEY,
    event_id            INT REFERENCES events(id),   -- which game/event this relates to

    -- What happened
    occurred_at         TIMESTAMPTZ NOT NULL,
    info_type           TEXT NOT NULL,               -- 'injury', 'lineup', 'score_change',
                                                     -- 'weather', 'trade', 'suspension', etc.
    description         TEXT NOT NULL,               -- "LeBron James ruled out (ankle)"
    severity            TEXT,                        -- 'major', 'minor', 'moderate'

    -- For score changes (live games)
    home_score          INT,
    away_score          INT,
    game_clock          TEXT,                        -- "Q3 4:32"
    period              INT,

    -- Source
    source              TEXT,                        -- "twitter", "espn", "official", "kalshi"
    source_url          TEXT,

    -- Affected entities
    player_id           INT REFERENCES players(id),
    team_id             INT REFERENCES teams(id),

    metadata            JSONB DEFAULT '{}',
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX idx_info_events_event ON information_events(event_id);
CREATE INDEX idx_info_events_time ON information_events(occurred_at);
CREATE INDEX idx_info_events_type ON information_events(info_type);
CREATE INDEX idx_info_events_player ON information_events(player_id);
```

### Collection Configuration

```sql
-- ============================================================
-- COLLECTION CONFIGS
-- How frequently to poll each data regime.
-- ============================================================
CREATE TABLE collection_configs (
    id                  SERIAL PRIMARY KEY,
    data_regime         data_regime NOT NULL UNIQUE,
    poll_interval_sec   INT NOT NULL,               -- seconds between polls
    description         TEXT,
    active              BOOLEAN NOT NULL DEFAULT true,

    -- When to start/stop relative to event
    start_offset_sec    INT,                        -- start polling X seconds before event
    stop_offset_sec     INT,                        -- stop polling X seconds after event

    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT now()
);

-- Default configs
INSERT INTO collection_configs (data_regime, poll_interval_sec, description, start_offset_sec, stop_offset_sec) VALUES
    ('pre_game',    300,  'Every 5 min, starting 48h before game',     172800, 0),
    ('live',        30,   'Every 30 sec during game',                   0,      7200),
    ('futures',     1800, 'Every 30 min for long-term markets',         NULL,   NULL),
    ('player_prop', 300,  'Every 5 min pre-game, 30 sec live',         172800, 7200);
```

### Analysis Support Tables

```sql
-- ============================================================
-- PROBABILITY PATHS (Materialized / Computed)
-- Clean, resampled probability time series for analysis.
-- Populated by ETL jobs, not direct collection.
-- ============================================================
CREATE TABLE probability_paths (
    id                  BIGSERIAL PRIMARY KEY,
    market_id           INT NOT NULL REFERENCES markets(id),

    -- Uniform time grid
    t                   TIMESTAMPTZ NOT NULL,      -- resampled timestamp
    tau                 DECIMAL(12,6),              -- time-to-expiry in hours
    tau_fraction        DECIMAL(8,6),               -- fraction of total market life elapsed (0 to 1)

    -- Probability
    p                   DECIMAL(5,4) NOT NULL,      -- mid price / probability
    logit_p             DECIMAL(8,4),               -- logit(p)
    log_odds            DECIMAL(8,4),               -- same as logit, explicit name

    -- Returns
    dp                  DECIMAL(6,4),               -- p(t) - p(t-1)
    dp_squared          DECIMAL(8,6),               -- (dp)^2 for realized variance
    d_logit             DECIMAL(8,4),               -- logit(p(t)) - logit(p(t-1))

    -- Rolling realized vol (e.g., over last N observations)
    realized_vol_20     DECIMAL(8,6),               -- 20-period realized vol
    realized_vol_50     DECIMAL(8,6),               -- 50-period realized vol

    -- Context
    data_regime         data_regime,
    resample_interval   TEXT,                       -- '1min', '5min', '30min', etc.

    UNIQUE (market_id, t, resample_interval)
);

CREATE INDEX idx_paths_market ON probability_paths(market_id, t);
CREATE INDEX idx_paths_regime ON probability_paths(data_regime, t);

-- ============================================================
-- MODEL FITS
-- Store fitted model parameters per market or cohort.
-- ============================================================
CREATE TABLE model_fits (
    id                  SERIAL PRIMARY KEY,
    market_id           INT REFERENCES markets(id),  -- null if fit to a cohort

    -- What model
    model_name          TEXT NOT NULL,               -- 'wright_fisher', 'jacobi', 'logit_normal', etc.
    model_version       TEXT,

    -- Fitted parameters (flexible JSONB)
    -- e.g. {"sigma_0": 0.45, "alpha": 0.8, "h_function": "power_law", "h_alpha": 0.5}
    parameters          JSONB NOT NULL,

    -- Fit quality
    log_likelihood      DECIMAL(12,4),
    aic                 DECIMAL(12,4),
    bic                 DECIMAL(12,4),
    n_observations      INT,
    residual_stats      JSONB,                       -- {"mean": ..., "std": ..., "skew": ..., "kurt": ...}

    -- What data was used
    fit_start           TIMESTAMPTZ,
    fit_end             TIMESTAMPTZ,
    data_regime         data_regime,
    sport_code          sport_type,
    market_type_filter  market_type,

    -- Metadata
    notes               TEXT,
    metadata            JSONB DEFAULT '{}',
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX idx_model_fits_market ON model_fits(market_id);
CREATE INDEX idx_model_fits_model ON model_fits(model_name);

-- ============================================================
-- JUMP DETECTIONS
-- Results of jump detection analysis (BN-S, Lee-Mykland, etc.)
-- ============================================================
CREATE TABLE jump_detections (
    id                  BIGSERIAL PRIMARY KEY,
    market_id           INT NOT NULL REFERENCES markets(id),

    -- When and how big
    detected_at         TIMESTAMPTZ NOT NULL,
    jump_size           DECIMAL(6,4) NOT NULL,      -- change in probability
    pre_jump_price      DECIMAL(5,4),
    post_jump_price     DECIMAL(5,4),
    logit_jump_size     DECIMAL(8,4),               -- change in logit(p)

    -- Detection method
    method              TEXT NOT NULL,               -- 'bn_s', 'lee_mykland', 'threshold'
    test_statistic      DECIMAL(8,4),
    p_value             DECIMAL(8,6),

    -- Correlation with information events
    info_event_id       INT REFERENCES information_events(id),
    time_to_info_sec    INT,                        -- seconds between jump and nearest info event

    metadata            JSONB DEFAULT '{}',
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX idx_jumps_market ON jump_detections(market_id, detected_at);
CREATE INDEX idx_jumps_method ON jump_detections(method);
```

### Useful Views

```sql
-- ============================================================
-- VIEWS for common queries
-- ============================================================

-- Latest snapshot per market (for dashboard/monitoring)
CREATE VIEW v_latest_snapshots AS
SELECT DISTINCT ON (market_id)
    ms.*,
    m.title AS market_title,
    m.market_type,
    m.threshold,
    e.title AS event_title,
    e.scheduled_start,
    e.data_regime AS event_regime
FROM market_snapshots ms
JOIN markets m ON m.id = ms.market_id
JOIN events e ON e.id = m.event_id
WHERE m.status = 'open'
ORDER BY market_id, captured_at DESC;

-- Market summary with settlement info
CREATE VIEW v_market_summary AS
SELECT
    m.id,
    m.title,
    m.market_type,
    m.threshold,
    m.settlement_value,
    e.title AS event_title,
    e.data_regime,
    s.code AS sport,
    COUNT(ms.id) AS snapshot_count,
    MIN(ms.captured_at) AS first_snapshot,
    MAX(ms.captured_at) AS last_snapshot,
    EXTRACT(EPOCH FROM MAX(ms.captured_at) - MIN(ms.captured_at)) / 3600.0 AS hours_tracked
FROM markets m
JOIN events e ON e.id = m.event_id
JOIN sports s ON s.id = e.sport_id
LEFT JOIN market_snapshots ms ON ms.market_id = m.id
GROUP BY m.id, m.title, m.market_type, m.threshold, m.settlement_value,
         e.title, e.data_regime, s.code;

-- Settled markets with full path stats (for model fitting)
CREATE VIEW v_settled_markets AS
SELECT
    m.*,
    e.data_regime,
    e.scheduled_start,
    s.code AS sport,
    COUNT(ms.id) AS path_length,
    MIN(ms.mid_price) AS min_price,
    MAX(ms.mid_price) AS max_price,
    AVG(ms.spread) AS avg_spread
FROM markets m
JOIN events e ON e.id = m.event_id
JOIN sports s ON s.id = e.sport_id
LEFT JOIN market_snapshots ms ON ms.market_id = m.id
WHERE m.settlement_value IS NOT NULL
GROUP BY m.id, e.data_regime, e.scheduled_start, s.code;
```

---

## Data Volume Estimates

| Regime | Markets/Day | Snapshots/Market | Rows/Day | Rows/Season |
|--------|-------------|------------------|----------|-------------|
| Pre-game (NBA) | ~50 | ~576 (48h × 12/hr) | 28,800 | ~6M |
| Live (NBA) | ~50 | ~360 (3h × 2/min) | 18,000 | ~4M |
| Futures (NBA) | ~30 | ~48 (24h / 30min) | 1,440 | ~500K |
| Player props (NBA) | ~200 | ~600 | 120,000 | ~25M |
| **NFL (similar)** | ~100 | varies | ~80,000 | ~5M |
| **Total** | | | | **~40M/yr** |

40M rows/year is very manageable for Postgres. Consider TimescaleDB extension for time-series optimization if it grows significantly.

---

## Future Extensions

- **TimescaleDB hypertables** for automatic time-based partitioning of snapshots/candlesticks
- **Cross-market correlation tables** for multi-market analysis
- **Option pricing results tables** for storing computed prices, Greeks, vol surfaces
- **User portfolio / paper trading tables** for the platform prototype
- **Sportsbook odds tables** for cross-referencing traditional odds with Kalshi probabilities

---

## Migration Notes

- Start with `sports`, `teams`, `players`, `events`, `markets`, `market_snapshots`, `collection_configs`
- Add `trades`, `orderbook_snapshots`, `information_events` once we understand what Kalshi provides
- Add `probability_paths`, `model_fits`, `jump_detections` once analysis pipeline is built
- Views can be added anytime

---

## Implementation Status (Feb 2026)

### Completed

All 14 tables are implemented as EF Core entities in `.NET 9` with Npgsql and managed via EF Core migrations. The schema is live on a local PostgreSQL 16 database (`sportsoptions`).

**Solution structure:**
```
SportsOptions/
├── src/
│   ├── SportsOptions.Domain/           # Entities, enums, interfaces
│   ├── SportsOptions.Infrastructure/   # EF Core DbContext, migrations, bulk insert
│   ├── SportsOptions.KalshiClient/     # HttpClient wrapper + rate limiting
│   └── SportsOptions.Pipeline/         # Continuous pipeline (4 workers)
│       ├── Mapping/                    # KalshiToEntityMapper
│       ├── Scheduling/                 # DataRegimeResolver
│       └── Etl/                        # ProbabilityPathBuilder, EtlOptions, ProbabilityPathWorker
└── tests/
    └── SportsOptions.Tests/            # 93 unit tests (xUnit)
```

**Pipeline architecture (4 workers, single process):**
```
SportsOptions.Pipeline (runs indefinitely)
  ├── MarketDiscoveryWorker      — every 15min: discover open events/markets from Kalshi
  ├── HistoricalBackfillWorker   — every 4h: backfill settled markets → candlesticks table
  ├── LivePollingWorker          — every 5s tick: poll ≤3 open markets → market_snapshots table
  └── ProbabilityPathWorker      — every 6h: ETL candlesticks → probability_paths table
```

**Data provenance separation:**
- `candlesticks` table — historical OHLC data from Kalshi candlestick API (backfill writes here)
- `market_snapshots` table — point-in-time live poll data (poller writes here)
- `probability_paths` table — ETL output, resampled from candlesticks (not snapshots)

All three workers share the same `KalshiRateLimiter` (5 req/sec) via DI. Rate limit budget:
- Live polling: ~0.6 req/sec (3 polls per 5-sec tick)
- Market discovery: ~0.01 req/sec (pages every 15 min)
- Backfill: uses remaining ~4.4 req/sec during active cycles

**Pipeline tracking columns (on `markets` table):**
- `candlesticks_backfilled` (bool, default false) — skip already-backfilled markets on re-runs
- `last_polled_at` (timestamptz?) — track when live poller last fetched this market
- `probability_paths_built` (bool, default false) — skip already-ETL'd markets

**Entity mapping notes:**
- PostgreSQL enums (`sport_type`, `market_type`, etc.) are stored as `TEXT` with string conversion in EF Core, not as native PG enums — simpler for migrations.
- `JSONB` columns (`metadata`, `external_ids`, `bids`, `asks`, etc.) are mapped as `string` properties with `HasColumnType("jsonb")`.
- `DECIMAL(5,4)` probability columns use `HasPrecision(5,4)` in fluent configuration.
- All unique constraints from the DDL are implemented via `HasIndex(...).IsUnique()`.
- `market_snapshots`, `candlesticks`, and `probability_paths` use Npgsql binary COPY for bulk insert (via temp table + ON CONFLICT DO NOTHING), not EF Core SaveChanges — critical for time-series performance.

**Data currently in DB (as of Feb 22, 2026):**
- 6 sports (NBA, NFL, MLB, NHL, Soccer, Other)
- 4 collection configs (pre_game, live, futures, player_prop)
- 3,332+ events (multi-series backfill)
- 5,386+ markets (37 with candlesticks_backfilled=true)
- 15,548+ market snapshots (candlestick-derived hourly observations)
- 0 probability_paths (ETL not yet run on enough settled data)

**Not yet populated:** `teams`, `players`, `trades`, `orderbook_snapshots`, `information_events`, `model_fits`, `jump_detections`

**Research notebook framework (created 2026-02-23):** Python notebooks in `research/` directory are written but have NOT been executed yet. `jump_detections` and `model_fits` remain empty until NB 05 and NB 08 are run (write calls are commented out by default). See `project-knowledge-base/research-notebook-framework.md` for full details.

**Fixed (Feb 22):** Market `status` mapping was using wrong vocabulary — Kalshi API sends `"active"`, `"determined"`, `"finalized"` but mapper expected `"open"`, `"settled"`. Fixed `MapStatus()` to recognize both vocabularies. Also added `with_nested_markets=true` to `GetEventsAsync()`. Existing data repaired via SQL UPDATE (1,761 rows fixed to `Settled`).

### Migrations
| Migration | Description |
|---|---|
| `20260223012301_InitialCreate` | Full schema: 13 tables, all indexes and constraints |
| `20260222200000_AddPipelineTrackingColumns` | Adds `candlesticks_backfilled`, `last_polled_at`, `probability_paths_built` to `markets` + composite index |
| `20260223035337_AddCandlesticksTable` | Creates `candlesticks` table with full OHLC columns, unique index on `(market_id, period_end, interval_minutes)` |

### Unit Tests (103 tests, all passing)
- `DataRegimeResolverTests` (21) — regime classification, priority, ComputeTimeToExpirySec
- `KalshiToEntityMapperTests` (40) — CentsToProbability, MapMarket status mapping (Kalshi API vocabulary), LiveSnapshotFromMarketDto, CandlestickToSnapshot, MapCandlestick
- `ProbabilityPathBuilderTests` (32) — logit clamping, Dp/DpSquared, TauFraction, rolling vol, end-to-end

### Architecture Change Log (Feb 22, 2026)

**Split pipeline into 4 workers with separate tables:**
- Extracted `MarketDiscoveryOrchestrator` from `BackfillOrchestrator` — handles open event/market discovery only
- `BackfillOrchestrator` now only fetches settled events and writes to `candlesticks` table (not `market_snapshots`)
- New `candlesticks` table preserves full OHLC structure (Price, YesAsk, YesBid) instead of flattening to snapshot
- `ProbabilityPathBuilder` now reads from `candlesticks` instead of `market_snapshots`
- `market_snapshots` is now exclusively for live poll data
- Default candlestick interval changed from 60 min to 1 min for finer granularity
