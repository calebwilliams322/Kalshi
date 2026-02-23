# Research Goals & Thesis Framework

## Core Question

Can we price options/derivatives on sports prediction market probabilities (Kalshi) using stochastic models calibrated to historical probability paths?

## Key Insight: Model Convergence

Multiple bounded diffusion models for probabilities on [0,1] — Wright-Fisher, Jacobi, Beta diffusion — converge to essentially the same form when transformed to logit space. In logit space (X = log(p/(1-p))), the dynamics reduce to a diffusion with:
- **Drift** (mean-reversion? directional? zero?)
- **Volatility** (constant? time-dependent? state-dependent?)
- **Jumps** (discrete information shocks)

This means the empirical work is about characterizing these three components from real data, not choosing between competing model families.

## What We Need to Determine Empirically

### 1. Drift Structure
- Is there systematic drift in probability paths? (efficient market hypothesis says no)
- Is there mean-reversion in logit space? (pulled toward some "fair" value?)
- Does drift differ pre-game vs live vs futures?
- Does drift differ by market type (spread, total, moneyline, player prop)?
- Comparison to real options: equity options assume risk-neutral drift, what's the analog here?

### 2. Volatility Structure
- **Level**: What is the baseline volatility for each market type/regime?
- **Time dependence**: Does vol increase near expiry (like equity pinning) or decrease (information resolves)?
- **State dependence**: Is vol higher near p=0.5 (maximum uncertainty) and lower near 0 or 1? This is the natural [0,1] boundary effect.
- **Term structure**: How does vol scale with time-to-expiry?
- **Vol of vol**: Is volatility itself stochastic?
- Comparison to real options: implied vol smile/surface analog for sports markets

### 3. Jump Component
- **Frequency**: How often do sudden probability shifts occur?
- **Magnitude**: Distribution of jump sizes
- **Timing**: Are jumps more common during certain periods (e.g., during games, near tip-off)?
- **Correlation with information events**: Do jumps correspond to injuries, scoring runs, lineup changes?
- **Market type differences**: Player props likely jump more than futures
- Comparison to real options: earnings jumps, event-driven vol

### 4. Regime-Specific Dynamics
Different data regimes likely have fundamentally different dynamics:
- **Pre-game**: Slow information arrival, moderate vol, possible drift as market corrects
- **Live/in-play**: Fast-moving, high vol, frequent jumps from scoring, dominated by game state
- **Futures**: Very slow, low vol, long time horizons, mostly drift
- **Player props**: Mix of pre-game and live, threshold-based payoff creates different dynamics

### 5. Series-Specific Dynamics
Different market types within the same regime may behave differently:
- **KXNBAGAME** (moneylines): Binary win/lose, bounded, game-state driven
- **KXNBASPREAD** (point spreads): More continuous, can cross threshold multiple times
- **KXNBATOTAL** (over/unders): Accumulating stat, one-directional during game
- **KXNBAPTS** (player points): Individual performance, more volatile, injury risk
- Need to determine: which series can be pooled for calibration vs which need separate models?

### 6. Option Pricing
Once dynamics are characterized:
- Price binary options (digital calls/puts on probability reaching a level)
- Price barrier options (knock-in/knock-out at probability levels)
- Compute Greeks (delta, gamma, vega, theta)
- Build implied volatility surfaces
- Comparison to real options: Black-Scholes analog for bounded processes, vol surface construction

### 7. Market Efficiency & Edge
- Are Kalshi prices "fair" given the fitted model?
- Systematic mispricings (e.g., overpriced favorites, vol risk premium)?
- Comparison to traditional sportsbook odds — does Kalshi add information?
- Can a simple trading strategy based on model fair values generate positive expected returns?

## Analogies to Traditional Options Markets

| Concept | Equity Options | Sports Probability Options |
|---------|---------------|---------------------------|
| Underlying | Stock price S(t) | Probability p(t) ∈ [0,1] |
| Domain | (0, ∞) | (0, 1) bounded |
| Transform | log(S) → GBM | logit(p) → diffusion |
| Drift | Risk-free rate r | Market efficiency → ~0? |
| Volatility | σ (implied vol surface) | σ(t, p) to be determined |
| Jumps | Earnings, events | Injuries, scoring, lineups |
| Expiry | Fixed date | Game end / settlement |
| Settlement | Cash/physical | Binary (yes=1, no=0) |
| Vol smile | Skew from jump risk | Boundary effects at 0/1? |

## Data Available

- **KXNBAGAME**: Moneylines (backfilling — ~2000 settled markets)
- **KXNBASPREAD**: Spreads (backfilling)
- **KXNBATOTAL**: Over/unders (~9500 markets, ~8700 with candles)
- **KXNBAPTS**: Player points (~9900 markets, ~9700 with candles)
- **KXWNBAGAME**: WNBA moneylines (~600 markets, complete)
- Plus player props (rebounds, assists, 3pt, blocks, double/triple doubles), futures, draft markets
- All at 1-minute candlestick resolution with full OHLC (price, yes_ask, yes_bid)
- Date range: ~late 2024 through present
