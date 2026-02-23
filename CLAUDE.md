# Kalshi Sports Options

## IMPORTANT: Project Knowledge Base
**Always review `SportsOptions/project-knowledge-base/` for detailed context before making decisions.** This folder contains comprehensive documentation on the project's theory, research plan, database schema, API details, and current status. Key files:
- `project-proposal.md` — Full project overview and motivation
- `research-goals.md` — Core research questions and equity market analogies
- `thesis-empirical-research-plan.md` — Detailed empirical studies, tests, and thesis outline
- `database-schema.md` — Full SQL DDL, implementation status, data volumes, migration notes
- `research-notebook-framework.md` — Python notebook framework status, dependencies, and sequence
- Stochastic model theory: `research-wright-fisher-diffusion.md`, `research-jacobi-diffusion.md`, `research-logit-normal-diffusion.md`, `research-brownian-bridge-and-jump-diffusion.md`, `research-martingale-theory-and-risk-neutral-measure.md`, `research-time-changed-wright-fisher.md`
- `research-kalshi-api.md` — Kalshi API specifics

## Project Overview
Exploring whether options/derivatives on sports prediction market probabilities can be priced using stochastic models calibrated to historical probability paths. Core insight: all bounded diffusion models (Wright-Fisher, Jacobi, Beta) converge to the same form in logit space — a diffusion with drift + volatility + jumps.

## Repository Structure
- **SportsOptions/** — C#/.NET pipeline + Python research framework
  - `src/` — .NET pipeline ingesting Kalshi NBA prediction market data into PostgreSQL
  - `research/` — Python/Jupyter notebook framework for empirical analysis and model calibration
  - `project-knowledge-base/` — Detailed project documentation (theory, schema, research plan)
- **kalshi_client/** — Kalshi API client utilities

## Database
- PostgreSQL `sportsoptions` on localhost:5432
- Connection: `postgresql://calebwilliams@localhost:5432/sportsoptions`
- ~28K markets, ~8M+ candlesticks at 1-min resolution
- See `SportsOptions/CLAUDE.md` for full schema details

## Research Framework (research/)

### Status: CREATED BUT NOT YET RUN (as of 2026-02-23)
- All 12 notebooks and shared utilities have been written
- **No notebook has been executed yet** — all outputs are empty
- Dependencies (`requirements.txt`) have NOT been installed yet
- DB connection has NOT been verified from Python yet
- `jump_detections` and `model_fits` tables are EMPTY — will be populated by NB 05 and NB 08
- Placeholder model params in NB 09-12 need to be replaced with calibrated values from NB 08

### Shared Utilities (research/shared/)
- `db.py` — SQLAlchemy engine, load_markets/candlesticks/probability_paths, write_jump_detections/model_fits
- `transforms.py` — logit/inv_logit (clamped), cents_to_prob, realized_vol, annualize_vol
- `plots.py` — set_style, plot_path, plot_distribution, plot_vol_surface/3d

### Notebook Sequence
| NB | Topic | Depends On | Writes to DB? |
|----|-------|-----------|---------------|
| 01 | Data Exploration | — | No |
| 02 | Drift Analysis | 01 | No |
| 03 | Volatility Estimation | 01 | No |
| 04 | Volatility Surface | 03 | No |
| 05 | Jump Detection | 01, 03 | Yes → jump_detections |
| 06 | Regime Dynamics | 01-05 | No |
| 07 | Series Comparison | 01-06 | No |
| 08 | Model Calibration | 02-07 | Yes → model_fits |
| 09 | Option Pricing | 08 | No |
| 10 | Greeks & Implied Vol | 08, 09 | No |
| 11 | Market Efficiency | 08-10 | No |
| 12 | Backtest Strategy | 08-11 | No |

### Before First Run
1. `cd research && pip install -r requirements.txt`
2. Run NB 01 first to verify DB connection and data availability
3. DB writes in NB 05 and NB 08 are commented out by default — uncomment intentionally

## Key Design Decisions
- All analysis done in logit space (logit(p) = log(p/(1-p))) — unbounded, better-behaved diffusion
- Probabilities clamped to [0.01, 0.99] before logit transform to avoid boundary blowup
- Default resample interval: 5min for probability paths
- DB writes disabled by default in notebooks to prevent accidental data corruption
