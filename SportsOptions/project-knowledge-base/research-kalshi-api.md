# Kalshi API Research: Data Collection Capabilities

## Base URLs

```
Live REST:  https://api.elections.kalshi.com/trade-api/v2
Live WS:    wss://api.elections.kalshi.com/trade-api/ws/v2
Demo REST:  https://demo-api.kalshi.co/trade-api/v2
Demo WS:    wss://demo-api.kalshi.co/trade-api/ws/v2
```

---

## 1. Available Endpoints

### Market Data (No Auth Required)

| Endpoint | Description | Already in Client? |
|----------|-------------|:------------------:|
| `GET /series` | List series (filter by `category=Sports`) | No |
| `GET /events` | List events (filter by `series_ticker`, `status`) | Yes |
| `GET /events/{event_ticker}` | Single event with nested markets | Yes |
| `GET /markets` | List markets (filter by series, event, status, tickers) | Yes |
| `GET /markets/{ticker}` | Single market details | Yes |
| `GET /markets/{ticker}/orderbook` | Full order book depth | Yes (raw requests) |
| `GET /trades` | Public trade tape (filter by ticker) | Yes |
| `GET /series/{series}/markets/{ticker}/candlesticks` | OHLC candlestick data | Yes |

### Trading/Portfolio (Auth Required)

| Endpoint | Description |
|----------|-------------|
| `GET /portfolio/balance` | Account balance |
| `GET /portfolio/positions` | Current positions |
| `GET /portfolio/fills` | Trade executions |
| `GET /portfolio/settlements` | Settlement history |
| `POST /portfolio/orders` | Place order |
| `DELETE /portfolio/orders/{id}` | Cancel order |
| `POST /portfolio/orders/batched` | Batch create (max 20) |

---

## 2. Historical Data

### What's Available

**Settled markets via REST:**
- `GET /events?series_ticker=...&status=settled` — resolved events
- `GET /markets?series_ticker=...&status=settled` — resolved markets
- Each includes `result` field (`"yes"` or `"no"`) and `settlement_ts`
- Paginate with cursor-based pagination

**Candlestick / OHLC endpoint:**
```
GET /series/{series_ticker}/markets/{ticker}/candlesticks
    ?start_ts=<unix>&end_ts=<unix>&period_interval=<minutes>
```

- `period_interval` in minutes (1, 5, 15, 60, etc.)
- Data goes back to when the market was first listed
- **Works for settled markets** — can backfill historical data
- Must know the ticker and series

### Limitations
- **No bulk download endpoint** — must iterate market-by-market
- No CSV export or data warehouse access
- Historical backfill requires: enumerate tickers → fetch candlesticks per ticker

---

## 3. Market Structure (Series > Events > Markets)

**Series** (e.g., `KXNBAPTS`, `KXNBASPREAD`):
- Top-level grouping by category/sport/market-type
- Discover via `GET /series?category=Sports`

**Events** (e.g., `NBAGAME20261012`):
- Group of related markets for a single game
- Fields: `event_ticker`, `series_ticker`, `title`, `category`, `strike_date`, nested `markets` array

**Markets** (individual YES/NO binary contracts):
- `ticker`, `event_ticker`, `title`
- `yes_bid`, `yes_ask`, `no_bid`, `no_ask` (in **cents**, 1-99)
- `last_price`, `volume`, `status`
- `result`: `"yes"` or `"no"` after settlement (null while open)
- `settlement_ts`: timestamp of settlement

### Price Semantics
All prices in **cents** (1-99). `yes_price = 65` → $0.65 → 65% implied probability.
Contracts resolve to $1.00 (YES) or $0.00 (NO).

---

## 4. Sports Coverage

### Known Series
- `KXNBAPTS` — NBA player points (alt-lines)
- `KXNBASPREAD` — NBA spreads
- NFL available
- Use `GET /series?category=Sports` to discover all current sports series dynamically

### Market Types Observed
1. **Player props** — "LeBron James: 25+ points" (multiple thresholds per player)
2. **Spreads** — "Lakers wins by over 5.5 Points"
3. **Moneylines** — "Lakers win?" (binary YES/NO)
4. **Totals** — Over/under total points

---

## 5. Rate Limits

| Tier | Read Requests/sec |
|------|:-----------------:|
| Basic (default) | ~20/sec |
| Advanced | Higher (unspecified) |
| Premier | Higher (unspecified) |
| Prime | ~400/sec |

At Basic tier: ~1,200 requests/minute. Bulk backfill of 500 markets' candlesticks ≈ 25 seconds.

---

## 6. WebSocket / Streaming

**WebSocket IS available** but **not yet implemented** in the client (only URL stored).

Typically provides:
- Orderbook updates (real-time depth changes)
- Trade feed (individual trades as they happen)
- Market status changes (open/close/settlement)
- Subscribe per-ticker or per-event

**Critical for SportsOptions**: WebSocket is far more efficient than polling for live game data (sub-30-second granularity).

---

## 7. Authentication

- RSA key pair authentication
- Live keys: https://kalshi.com/account/profile
- Demo keys: https://demo.kalshi.co/ (separate account)
- **Auth NOT required** for public market data — simplifies the pipeline significantly

---

## 8. Pagination

Cursor-based pagination on all list endpoints:

```
GET /events?series_ticker=...&limit=200&cursor=<cursor>
```

- `limit` up to 200 per page
- `cursor` returned in response; pass to next request
- Empty/null cursor = end of results

---

## 9. Order Book Data

Full depth of book available:

```
GET /markets/{ticker}/orderbook?depth=<N>
```

- Optional `depth` parameter limits price levels
- Omit `depth` for complete book
- No auth required

---

## 10. Trade Data

Individual public trades available:

```
GET /trades?ticker=<ticker>&limit=100
```

- Filter by ticker for specific market
- Supports pagination for full trade history
- Records include: timestamp, price, quantity, side
- **Highest-resolution price data available** (tick-level)

---

## 11. Settlement Data

- Settled markets have `status: "settled"` and `result: "yes"` or `"no"`
- `settlement_ts` provides exact settlement time
- Query via `GET /markets?status=settled`
- `result == "yes"` → settled at 1 (event occurred)
- `result == "no"` → settled at 0 (event didn't occur)

---

## 12. No Bulk Download

No bulk export exists. Recommended backfill approach:

1. Enumerate settled markets via paginated `GET /markets?status=settled&series_ticker=...`
2. For each: fetch candlesticks + trade tape
3. Store in PostgreSQL
4. Respect rate limits (~20 req/sec at Basic tier)

---

## Summary: Data Collection Matrix

| Data Type | Auth? | Historical? | Real-time? | Resolution |
|-----------|:-----:|:-----------:|:----------:|:----------:|
| Series list | No | N/A | Yes | — |
| Events | No | Yes | Yes | — |
| Markets | No | Yes | Yes | — |
| Order book | No | Snapshot only | Yes | Full depth |
| Public trades | No | Yes (paginated) | Yes | Tick-level |
| Candlesticks | No | Yes | Yes | 1-min minimum |
| WebSocket streams | Yes | No | Yes | Sub-second |
| Settlement outcomes | No | Yes | Yes | — |

---

## What Has Been Built

### Historical Backfill Pipeline (Complete)

Full .NET 9 solution implementing automated backfill from Kalshi REST API → PostgreSQL:

```
SportsOptions/
├── SportsOptions.sln
├── src/
│   ├── SportsOptions.Domain/           # 4 enums, 13 entities, interfaces
│   ├── SportsOptions.Infrastructure/   # EF Core DbContext, migrations, Npgsql bulk insert
│   ├── SportsOptions.KalshiClient/     # HttpClient wrapper, rate limiting, pagination
│   └── SportsOptions.Pipeline/         # BackgroundService: backfill orchestrator
└── tests/
    └── SportsOptions.Tests/
```

**Key capabilities:**
- Auto-discovers sports series via `GET /series?category=Sports` (1,384 series found)
- Enumerates settled events + markets per series, upserts into PostgreSQL
- Fetches candlestick OHLC data per market → bulk inserts as `market_snapshots`
- Configurable: series filter, candlestick interval (1/5/15/60 min), trade fetching toggle
- Rate limiting via `TokenBucketRateLimiter` (5 req/sec, burst 10) + Polly retry with exponential backoff
- Bulk insert via Npgsql binary COPY with explicit temp table + ON CONFLICT DO NOTHING
- Cents → decimal probability conversion in mapper layer

**Configuration** (`appsettings.json`):
- `SeriesFilter`: limit to specific series (e.g., `["KXNBASPREAD"]`) or empty for all
- `CandlestickIntervalMinutes`: 1, 5, 15, or 60
- `FetchTrades`: enable/disable trade tape collection
- `MaxMarketsPerRun`: limit markets processed per run (-1 = unlimited)

**Verified working:** 6 sports, 1,093 events, 1,749 markets, 498+ snapshots inserted from KXNBASPREAD series.

### Key Implementation Details

- **Hybrid ORM**: EF Core 9 for schema/migrations/CRUD, raw Npgsql COPY for bulk time-series inserts
- **IAsyncEnumerable pagination**: streaming cursor-based pagination — callers don't manage cursors
- **DelegatingHandler rate limiter**: every HTTP request auto-throttled, no caller burden
- **Idempotent upserts**: markets/events use EF upsert logic; snapshots use ON CONFLICT DO NOTHING
- **Dedicated connections for bulk ops**: bulk insert service uses its own NpgsqlConnection to avoid EF Core connection state conflicts

### Known Issues / Gotchas

- `settlement_value` from Kalshi API is a **number** (not string) — DTO uses `JsonElement?`
- Candlestick `yes_ask`/`yes_bid`/`price` are **nested OHLC objects** (open/high/low/close/mean), not plain ints
- `period_interval` must be from set {1, 5, 15, 60} — other values return 400
- Candlestick endpoint requires `start_ts` parameter — cannot omit
- At Basic tier, aggressive polling triggers 429s — 5 req/sec with burst 10 and exponential backoff works well
- HttpClient `BaseAddress` **must** have a trailing slash for relative URL resolution to work correctly
- Bulk insert must use a **separate NpgsqlConnection** from EF Core's to avoid `NpgsqlOperationInProgressException` (connection state conflicts with COPY protocol)
- Temp table for bulk insert must be **explicitly defined** (not `LIKE ... INCLUDING DEFAULTS`) to avoid inheriting identity column constraints

---

## What Still Needs to Be Built

1. **WebSocket client** — for live game sub-second data
2. **Trade tape collector** — enable `FetchTrades` and verify bulk trade inserts
3. **Broader series backfill** — remove `SeriesFilter` to backfill all 1,384 sports series
4. **Settlement tracker** — pair probability paths with final outcomes
5. **Information event correlation** — external data sources for jump detection
6. **Live polling service** — real-time snapshot collection using `CollectionConfig` intervals
