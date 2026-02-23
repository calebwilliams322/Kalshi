# Project Notes

## IMPORTANT: Project Knowledge Base
**Always review `SportsOptions/project-knowledge-base/` for detailed context before making decisions.** This folder contains comprehensive documentation on the project's theory, research plan, database schema, API details, and current status. Key files:
- `project-proposal.md` — Full project overview and motivation
- `research-goals.md` — Core research questions and equity market analogies
- `thesis-empirical-research-plan.md` — Detailed empirical studies, tests, and thesis outline
- `database-schema.md` — Full SQL DDL, implementation status, data volumes, migration notes
- `research-notebook-framework.md` — Python notebook framework status, dependencies, and sequence
- `research-wright-fisher-diffusion.md` / `research-jacobi-diffusion.md` / `research-logit-normal-diffusion.md` / `research-brownian-bridge-and-jump-diffusion.md` / `research-martingale-theory-and-risk-neutral-measure.md` / `research-time-changed-wright-fisher.md` — Stochastic model theory references
- `research-kalshi-api.md` — Kalshi API specifics

## Kalshi API
- OpenAPI spec: https://docs.kalshi.com/openapi.yaml
- API docs: https://docs.kalshi.com
- Always check the OpenAPI spec for endpoint parameters before guessing
- Base URL: https://api.elections.kalshi.com/trade-api/v2/

## Key API Endpoints & Parameters
- `GET /markets` supports: series_ticker, event_ticker, status, min_close_ts, max_close_ts, min_settled_ts, max_settled_ts, min_created_ts, max_created_ts, tickers
- `GET /events` supports: series_ticker, status, min_close_ts, with_nested_markets
- `GET /series` supports: category, tags
- Candlesticks: `GET /series/{seriesTicker}/markets/{ticker}/candlesticks` with start_ts, end_ts, period_interval

## Build & Run
- `dotnet build` from repo root
- Pipeline: `dotnet run --project src/SportsOptions.Pipeline`
- Tests: `dotnet test`
- DB: PostgreSQL `sportsoptions` on localhost:5432

## Architecture
- 4 workers: MarketDiscovery, HistoricalBackfill, LivePolling, ProbabilityPath
- candlesticks table = historical OHLC (backfill)
- market_snapshots table = live poll data
- Currently focused on NBA only (SeriesFilter: ["NBA"])

## Database Schema (Key Tables)
- **candlesticks** — 1-min OHLC: price_open/high/low/close, yes_ask/bid variants, volume, open_interest, data_regime, time_to_expiry_sec
- **probability_paths** — Pre-computed: p, logit_p, log_odds, dp, dp_squared, d_logit, realized_vol_20/50, tau, tau_fraction, data_regime, resample_interval
- **markets** — Metadata: kalshi_ticker, market_type, threshold, settlement_value, status, open/close/expiration times, volume, open_interest
- **events** — Event context: kalshi_series, event_type, data_regime, season, scheduled_start/end, home/away_team_id
- **jump_detections** — Write target (empty): market_id, detected_at, jump_size, pre/post_jump_price, logit_jump_size, method, test_statistic, p_value
- **model_fits** — Write target (empty): model_name, parameters (jsonb), log_likelihood, aic, bic, n_observations, residual_stats, data_regime

## Data Status
- ~28K markets, ~8M+ candlesticks at 1-min resolution
- probability_paths ETL computes: p, logit_p, dp, d_logit, realized_vol, tau
- jump_detections and model_fits tables exist but are EMPTY — waiting to be populated by research notebooks
