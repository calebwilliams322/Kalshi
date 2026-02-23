# Research Notebook Framework

## Overview

A Python/Jupyter notebook research framework in `SportsOptions/research/` that systematically characterizes drift, volatility, and jumps across regimes and series, calibrates stochastic models, prices options, and tests market efficiency — with constant comparison to traditional equity options markets.

**Created:** 2026-02-23

---

## Current Status: NOT YET RUN

- All 12 notebooks and 4 shared utility modules have been **written but never executed**
- Python dependencies (`requirements.txt`) have **NOT been installed** yet
- DB connection from Python has **NOT been verified** yet
- All notebook output cells are empty
- `jump_detections` table is **EMPTY** — will be populated by NB 05
- `model_fits` table is **EMPTY** — will be populated by NB 08
- Placeholder model params in NB 09–12 need to be replaced with calibrated values from NB 08 after it runs

### Before First Run
1. `cd research && pip install -r requirements.txt`
2. Run NB 01 first to verify DB connection and data availability
3. Confirm `probability_paths` table has data (depends on ProbabilityPathWorker ETL having run)
4. DB writes in NB 05 and NB 08 are **commented out by default** — uncomment intentionally after review

---

## Directory Structure

```
research/
├── requirements.txt          — numpy, pandas, scipy, matplotlib, seaborn, sqlalchemy,
│                               psycopg2-binary, statsmodels, jupyter, arch
├── shared/
│   ├── __init__.py           — Re-exports all shared utilities
│   ├── db.py                 — SQLAlchemy engine + query helpers
│   ├── transforms.py         — logit/inv_logit, cents_to_prob, realized_vol, annualize_vol
│   └── plots.py              — Plotting defaults + helpers (set_style, plot_path, plot_distribution, plot_vol_surface)
├── 01_data_exploration.ipynb
├── 02_drift_analysis.ipynb
├── 03_volatility_estimation.ipynb
├── 04_volatility_surface.ipynb
├── 05_jump_detection.ipynb
├── 06_regime_dynamics.ipynb
├── 07_series_comparison.ipynb
├── 08_model_calibration.ipynb
├── 09_option_pricing.ipynb
├── 10_greeks_and_implied_vol.ipynb
├── 11_market_efficiency.ipynb
└── 12_backtest_strategy.ipynb
```

---

## Shared Utilities

### `shared/db.py`
- Connection: `postgresql://calebwilliams@localhost:5432/sportsoptions`
- `get_engine()` — singleton SQLAlchemy engine
- `load_markets(series=None, status=None)` — markets + events join, filterable
- `load_candlesticks(market_id=None, series=None, interval_minutes=1)` — raw OHLC data
- `load_probability_paths(market_id=None, series=None, regime=None, resample="5min")` — pre-computed paths
- `execute_query(query, params)` — arbitrary SQL
- `write_jump_detections(df)` — write to jump_detections table (validates required columns)
- `write_model_fits(df)` — write to model_fits table (validates required columns)
- All queries use exact column names from the EF Core entity schema

### `shared/transforms.py`
- `logit(p, lo=0.01, hi=0.99)` — log(p/(1-p)) with clamping
- `inv_logit(x)` — sigmoid: 1/(1+exp(-x))
- `clamp(p, lo, hi)` — clip to [lo, hi]
- `cents_to_prob(c)` — c/100
- `realized_vol(series, window=20)` — rolling std of first differences
- `annualize_vol(vol, dt_minutes)` — scale to annual units

### `shared/plots.py`
- `set_style()` — seaborn whitegrid, consistent sizes
- `plot_path(df, title)` — dual-axis probability + logit overlay
- `plot_distribution(data, title)` — histogram + KDE + normal overlay
- `plot_vol_surface(df)` — heatmap of vol by (p, tau)
- `plot_vol_surface_3d(df)` — 3D surface plot

---

## Notebook Sequence & Dependencies

| NB | Topic | Depends On | Writes to DB? | Key Methods |
|----|-------|-----------|---------------|-------------|
| 01 | Data Exploration | — | No | Inventory counts, sample paths, return distributions, QQ-plots, coverage heatmap |
| 02 | Drift Analysis | 01 | No | T-tests by tau decile, autocorrelation, conditional drift, ADF tests |
| 03 | Volatility Estimation | 01 | No | Vol(p), vol(tau), 2D heatmap, cross-series, GARCH(1,1) |
| 04 | Volatility Surface | 03 | No | Binned surface, cubic interpolation + Gaussian smooth, 3D, term structure, skew/smile, monthly stability |
| 05 | Jump Detection | 01, 03 | **Yes → jump_detections** | Threshold (|d_logit| > k * local_vol), sensitivity, Laplace/Normal/Exp fits |
| 06 | Regime Dynamics | 01–05 | No | Per-regime stats, KS tests, transition analysis |
| 07 | Series Comparison | 01–06 | No | KS tests between series, vol surface correlation, pool-vs-separate recommendation |
| 08 | Model Calibration | 02–07 | **Yes → model_fits** | Constant-vol MLE, state-dep vol, Merton jump-diffusion, GARCH, LR tests |
| 09 | Option Pricing | 08 | No | MC simulator (logit diffusion ± jumps), binary/barrier options, parameter sensitivity |
| 10 | Greeks & Implied Vol | 08, 09 | No | Bump-and-revalue Greeks, implied vol via bisection |
| 11 | Market Efficiency | 08–10 | No | Calibration plots, favorite-longshot bias, time-varying efficiency, bid-ask analysis |
| 12 | Backtest Strategy | 08–11 | No | Simple static backtest, P&L/Sharpe/drawdown, sensitivity, walk-forward framework |

---

## DB Tables Used

| Table | Access | Notes |
|-------|--------|-------|
| `candlesticks` | Read | Raw 1-min OHLC (NB 01, 11) |
| `probability_paths` | Read | Pre-computed ETL output — **must have data before notebooks can run** |
| `markets` | Read | Market metadata, always joined via events |
| `events` | Read | Event context: kalshi_series, data_regime, timing |
| `jump_detections` | **Write** | Populated by NB 05 (currently empty, write call commented out) |
| `model_fits` | **Write** | Populated by NB 08 (currently empty, write call commented out) |

---

## Key Design Decisions

1. **Logit space throughout** — all modeling in logit(p) space (unbounded, better-behaved diffusion), transform back to p-space for payoffs
2. **Clamping at [0.01, 0.99]** — avoids logit boundary blowup
3. **Default resample = 5min** — probability_paths default query filter
4. **DB writes disabled by default** — NB 05 and 08 have write calls commented out
5. **Placeholder params in NB 09–12** — marked with TODO comments, need calibrated values from NB 08
6. **Self-contained notebooks** — each notebook imports shared utilities and can run independently (though results build on earlier notebooks)

---

## Mapping to Thesis Research Agenda

| Thesis Study | Notebook(s) | Status |
|-------------|-------------|--------|
| Study 1: Martingale Hypothesis | NB 02 (drift), NB 11 (efficiency) | Not run |
| Study 2: Volatility Function σ(p,t) | NB 03, NB 04 | Not run |
| Study 3: Jump Detection | NB 05 | Not run |
| Study 4: Calibration & Bias | NB 11, NB 12 | Not run |
| Study 5: Model Selection | NB 08 | Not run |
| Option Pricing Framework | NB 09, NB 10 | Not run |
