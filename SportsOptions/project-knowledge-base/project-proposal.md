# SportsOptions: An Options Framework for Sports Betting Markets

## Project Overview

SportsOptions is a quantitative research and engineering project that develops a mathematical framework for pricing **options on sports betting lines**, where the lines themselves — expressed as probabilities — are treated as the underlying asset.

To our knowledge, no existing service offers options contracts on sports betting line movements. Traditional sportsbooks allow bets on game outcomes. Prediction markets like Kalshi allow trading on event probabilities. But neither offers **derivatives on the price process of those probabilities** — contracts that pay off based on how a line *moves* rather than where it *settles*.

This project aims to fill that gap with rigorous mathematical foundations, empirical validation, and a working prototype.

---

## 1. Core Idea

In traditional finance, options derive their value from an underlying asset (a stock price, an index level, a commodity price). The dynamics of that underlying are modeled as a stochastic process, and option prices are derived from that model.

We propose treating **prediction market probabilities as the underlying asset**. A Kalshi market on "Lakers to cover -5.5" might trade at 62 cents (implying a 62% probability). That price moves over time — it responds to injury news, sharp money, public sentiment, and as game time approaches, it converges toward 0 or 100. These price paths are the underlying process.

An **option on this process** would be a contract like:

- "A call option struck at 70 cents on the Lakers -5.5 market, expiring 1 hour before tipoff" — this pays off if the line moves *above* 70 cents before the option expires.
- "A put option struck at 55 cents on the Celtics total points over 112.5, expiring at noon on game day" — this pays off if the market moves *below* 55 cents before the option expires.

The key insight: **the line movement itself is a tradeable, modelable stochastic process with well-defined mathematical properties.**

---

## 2. Why Prediction Market Probabilities (Not Traditional Odds)

Traditional sportsbook odds (-110, +150, etc.) are transformed representations of probabilities with embedded vig (the book's margin). Prediction market prices on platforms like Kalshi are cleaner for modeling because:

1. **They are already probabilities.** A Kalshi contract trading at $0.62 directly implies P = 0.62. No conversion needed.
2. **They are bounded on [0, 1].** This creates a natural mathematical structure — bounded stochastic processes with known boundary behavior.
3. **They are market-cleared prices** with visible order books, not dealer-set lines. This makes the efficient market hypothesis more testable.
4. **They converge to binary outcomes.** Every contract settles at exactly $0 or $1, giving the process a well-defined terminal condition.

That said, traditional sportsbook odds can be converted to implied probabilities and modeled similarly. Offering analytics in both formats could broaden the user base — quants think in probabilities, bettors think in American odds. The underlying math is the same.

---

## 3. The Core Modeling Challenge

### 3.1 What Makes This Different from Equities

Stock prices are typically modeled with Geometric Brownian Motion (GBM):

```
dS(t) = mu * S(t) * dt + sigma * S(t) * dW(t)
```

This produces log-normally distributed prices on (0, infinity) — unbounded above, with constant proportional volatility. **None of these properties hold for prediction market probabilities.**

A probability process p(t) representing a prediction market price must satisfy four fundamental constraints:

**Constraint 1: Boundedness**
```
p(t) in (0, 1) for all t < T
```
The process lives on the unit interval. Standard GBM violates this immediately.

**Constraint 2: Martingale Property**
```
E[p(T) | F_t] = p(t)
```
Under the assumption of market efficiency, the current price is the best forecast of the future price. There is no drift — if there were predictable drift, it would represent an arbitrage opportunity. This is directly analogous to the risk-neutral pricing measure in traditional finance, but here it arises naturally from the interpretation of prices as probabilities.

**Constraint 3: Binary Terminal Convergence**
```
p(T) -> {0, 1} almost surely as t -> T
```
At expiry (game completion), the event either happened or it didn't. The price must converge to exactly 0 or exactly 1. This is fundamentally different from stocks, which have no such terminal constraint.

**Constraint 4: Volatility Collapse**
```
sigma(p, t) -> 0 as t -> T
```
As the event approaches, uncertainty resolves. The volatility of the price process must shrink to zero at expiry — the outcome becomes increasingly determined. Early in the process (days before a game), large moves are possible. Minutes before settlement, the price is nearly fixed.

### 3.2 The Fundamental Equation

Given the martingale constraint (no drift), the dynamics reduce to:

```
dp(t) = sigma(p, t) * dW(t)
```

where W(t) is a standard Brownian motion. The **entire modeling problem** reduces to specifying the **volatility function sigma(p, t)**. This is where the mathematical and empirical work lives.

### 3.3 Volatility Function Structure

The volatility function must respect the constraints above. A natural decomposition:

```
sigma(p, t) = sigma_0 * g(p) * f(T - t)
```

where:
- **sigma_0** is a base volatility parameter (varies by sport, market type, etc.)
- **g(p)** captures the **probability-dependence** of volatility — how vol changes as the market moves toward 0 or 1
- **f(T - t)** captures the **time-dependence** — how vol changes as expiry approaches

**For g(p):** The natural candidate is **g(p) = p(1 - p)**. This is maximized at p = 0.5 (maximum uncertainty) and goes to zero at the boundaries (p = 0 or p = 1). When a market is near certainty, there's little room for movement. When it's a coin flip, volatility is highest.

**For f(T - t):** This must go to zero as T - t -> 0. Candidates include:
- f(tau) = sqrt(tau) — square root scaling (analogous to Brownian bridge)
- f(tau) = tau^alpha for some alpha > 0 — power law (to be estimated)
- f(tau) = log(1 + tau) — logarithmic decay

The empirical work will determine which functional form best fits observed data.

---

## 4. Candidate Stochastic Processes

Several well-studied processes naturally satisfy the constraints above. Each is a candidate model to test against empirical data.

### 4.1 Wright-Fisher Diffusion

**Origin:** Population genetics — models allele frequency evolution in finite populations.

```
dp(t) = sqrt(p(t) * (1 - p(t))) * dW(t)
```

(Scaled by a volatility parameter.)

**Properties:**
- Bounded on [0, 1]
- {0, 1} are absorbing boundaries — once reached, the process stays there
- Martingale (no drift term)
- Volatility scales as p(1-p), which is maximum at p = 0.5
- Well-studied: transition densities, moment formulas, and hitting time distributions are known
- Closely related to the Beta distribution (the stationary distribution of a mean-reverting variant)

**Relevance:** This is arguably the most natural starting point. The p(1-p) volatility scaling directly captures the "uncertainty-proportional volatility" property of prediction markets.

**Limitations:** Does not inherently include time-dependent volatility collapse. Needs augmentation with an f(T-t) term to model the approach to expiry.

### 4.2 Jacobi Diffusion

**Origin:** Mathematical finance and interest rate modeling.

```
dp(t) = kappa * (theta - p(t)) * dt + sigma * sqrt(p(t) * (1 - p(t))) * dW(t)
```

**Properties:**
- Bounded on [0, 1]
- Mean-reverting toward theta (long-run mean)
- Same p(1-p) volatility structure as Wright-Fisher
- The drift term allows for modeling markets that are not perfectly efficient

**Relevance:** If empirical analysis reveals that prediction market prices exhibit mean-reversion (e.g., overreaction followed by correction), the Jacobi diffusion captures this. The drift term kappa * (theta - p) could represent the market's tendency to correct toward a "true" probability.

**Considerations:** The presence of drift means this is NOT a martingale under the physical measure. This could be useful for modeling the real-world dynamics (P-measure) while using the driftless version for risk-neutral pricing (Q-measure). The gap between P and Q is itself an interesting empirical question — it represents the market's risk premium.

### 4.3 Logit-Normal Diffusion

**Approach:** Transform the bounded process to an unbounded one via the logit function, model the transformed process, then map back.

```
Let X(t) = logit(p(t)) = log(p(t) / (1 - p(t)))

Model X(t) as:
dX(t) = mu_X * dt + sigma_X * dW(t)    (arithmetic Brownian motion)

Then p(t) = 1 / (1 + exp(-X(t)))       (logistic transform back)
```

**Properties:**
- X(t) lives on (-infinity, +infinity) — standard diffusion theory applies
- p(t) is automatically bounded on (0, 1) via the logistic transform
- As X -> +infinity, p -> 1; as X -> -infinity, p -> 0
- The logit transform "stretches" the probability scale, making moves near 0 and 1 larger in logit space

**Relevance:** This is computationally convenient because all standard diffusion results apply to X(t). Option pricing in logit space may have closed-form solutions (since X is normal, options on X have Black-Scholes-like formulas, which can be transformed back to probability space).

**Considerations:** The mapping between logit-space volatility and probability-space volatility is nonlinear. Need to verify that the implied probability-space dynamics match empirical observations. Also need to handle the martingale constraint carefully — if X(t) is a martingale, p(t) is NOT a martingale (Jensen's inequality), and vice versa.

### 4.4 Brownian Bridge (Modified)

**Origin:** Standard probability theory — a Brownian motion conditioned to arrive at a specific endpoint.

```
Standard Brownian Bridge (endpoint B at time T):
dX(t) = (B - X(t)) / (T - t) * dt + dW(t)
```

**Adaptation for prediction markets:** A Brownian bridge naturally converges to a fixed endpoint at a fixed time. However, in our setting, the endpoint is *random* (either 0 or 1) and not known in advance. A possible approach:

- Model as a **mixture of two bridges** — one converging to 0 and one converging to 1
- The mixing probability is itself p(t)
- As new information arrives, the mixing weight updates

**Properties:**
- Natural volatility collapse as t -> T (the (T-t) denominator forces convergence)
- Well-understood mathematics
- Pinned endpoints match the binary settlement requirement

**Considerations:** The mixture framework adds complexity. May be more useful as an intuition-builder than a practical model. However, the volatility structure (scaling with T-t) is likely to appear in whatever model we ultimately use.

### 4.5 Time-Changed Wright-Fisher

**A hybrid approach combining the best features:**

```
dp(t) = sigma_0 * h(T - t) * sqrt(p(t) * (1 - p(t))) * dW(t)
```

where h(T - t) is a deterministic function that controls the time-scaling of volatility.

**Properties:**
- Inherits boundedness and p(1-p) scaling from Wright-Fisher
- h(T-t) provides the volatility collapse toward expiry
- Remains a martingale (no drift)
- Flexible: the function h can be estimated from data

**This is likely the most promising starting point.** It separates the modeling problem into two empirical questions:
1. Does the p(1-p) scaling fit the data? (Test against alternatives like p^a * (1-p)^b)
2. What does h(tau) look like? (Power law? Exponential? Sport-dependent?)

### 4.6 Jump-Diffusion Extensions

Real prediction markets exhibit **jumps** — sudden large moves caused by discrete information arrivals (injury announcements, lineup changes, weather reports). A pure diffusion model with continuous paths cannot capture these.

**Extension:**

```
dp(t) = sigma(p, t) * dW(t) + J(p, t) * dN(t)
```

where N(t) is a Poisson process with intensity lambda(t), and J is the jump size distribution.

**Considerations:**
- Jump intensity lambda(t) may increase near game time (more information arriving)
- Jump sizes may depend on current probability (a 2% move means different things at p=0.50 vs p=0.95)
- Merton's jump-diffusion framework from equity options could be adapted
- Empirically: can we identify and categorize jump events? (Correlate with news feeds?)

---

## 5. Option Pricing Under These Models

### 5.1 European Options

A European call on a prediction market probability:

```
C(p, t; K, T_opt) = E[(p(T_opt) - K)^+ | p(t) = p]
```

where T_opt is the option expiry (which must be before the event expiry T_event).

Under the Wright-Fisher or time-changed Wright-Fisher model, this expectation can be computed via:
- **Transition density:** If the transition density f(p', t' | p, t) is known, integrate directly
- **PDE approach:** Solve the Kolmogorov backward equation with appropriate boundary conditions
- **Monte Carlo:** Simulate paths and average payoffs (always available as a fallback)

For the logit-normal model, near-closed-form solutions may exist by transforming to logit space and applying standard normal distribution results.

### 5.2 The Greeks

Standard option sensitivities carry over with reinterpretation:

- **Delta** = dp_option / dp_underlying — sensitivity to the current probability level
- **Gamma** = d^2 C / dp^2 — convexity with respect to probability
- **Theta** = dC / dt — time decay (particularly interesting given the forced convergence)
- **Vega** = dC / d(sigma_0) — sensitivity to base volatility
- **Rho_tau** = dC / d(T - t) — sensitivity to time-to-event-expiry (unique to this setting; no direct analog in equity options)

The theta here is especially interesting: as the event approaches, two competing effects operate:
1. Option theta (time value decaying as option expiry approaches) — standard
2. Underlying volatility collapsing (reducing the option's potential payoff) — unique

### 5.3 Implied Volatility Surface

Given observed option prices (once a market exists, or synthetically constructed), we can invert the pricing model to extract implied volatilities. The **implied vol surface** would be parameterized by:

- **Moneyness** (K / p) — how far the strike is from the current probability
- **Option time-to-expiry** (T_opt - t)
- **Event time-to-expiry** (T_event - t) — a new dimension not present in equity options

This three-dimensional surface is richer than the standard equity vol surface and could reveal systematic patterns:
- Is there a volatility smile/skew in probability space?
- How does the surface change across sports? Market types?
- Are there persistent mispricings?

---

## 6. Empirical Research Agenda

### 6.1 Data Requirements

**Primary data source:** Kalshi API — historical market snapshots capturing probability paths from market open to settlement.

For each market, we need:
- Probability (mid price) at regular time intervals (ideally every 30 seconds to 5 minutes)
- Bid-ask spread over time
- Volume and open interest over time
- Settlement outcome (0 or 1)
- Event metadata (sport, market type, teams/players, game time)

**Secondary data sources:**
- Traditional sportsbook odds histories (for cross-validation and broader coverage)
- News/event feeds (for identifying information shocks and jump events)
- Game-level data (scores, play-by-play) for real-time probability benchmarking

### 6.2 Empirical Questions to Answer

**Q1: Is the martingale hypothesis valid?**
Test whether prediction market prices exhibit statistically significant drift. If drift exists, quantify it — this represents either market inefficiency or a risk premium.
- Method: Regress p(t+dt) - p(t) on p(t), time-to-expiry, and market characteristics
- Null hypothesis: zero drift (martingale)

**Q2: What is the empirical volatility function sigma(p, t)?**
Estimate how realized volatility depends on the current probability level and time to expiry.
- Method: Compute realized volatility in bins of (p, T-t), fit parametric models
- Compare g(p) = p(1-p) against alternatives: p^a * (1-p)^b, polynomial forms, nonparametric estimates
- Compare f(tau) candidates: sqrt(tau), tau^alpha, log(1+tau), piecewise

**Q3: Are there jumps? How frequent and how large?**
Identify discontinuous price movements and characterize their distribution.
- Method: Apply jump detection tests (Barndorff-Nielsen & Shephard, Lee & Mykland)
- Correlate detected jumps with information events
- Estimate jump intensity lambda(t) and jump size distribution

**Q4: Does volatility vary by market characteristics?**
- Sport (NBA, NFL, MLB, NHL, soccer, etc.)
- Market type (spread, total, moneyline, player prop)
- Day of week, time of day
- Magnitude of the event (regular season vs playoff)
- Liquidity level

**Q5: How does the bid-ask spread behave?**
The bid-ask spread is itself interesting — it reflects market maker uncertainty and liquidity.
- Does the spread widen before information events?
- Does it narrow as expiry approaches?
- Is it correlated with the volatility of the underlying probability?

**Q6: Can we construct a volatility index?**
Analogous to the VIX for equities — a "sports volatility index" that measures the market's expectation of future line movement. This could be constructed from a cross-section of option prices (once they exist) or estimated directly from realized vol.

---

## 7. Things That Excite Us About This Project

### 7.1 The Volatility Surface Is Uncharted Territory
Nobody has mapped the implied volatility surface for sports probability processes. Every sport, every market type, every time horizon is a new dataset. The patterns waiting to be discovered — smiles, skews, term structures — could reveal deep structure in how sports betting markets process information.

### 7.2 Information Shocks Are Observable and Categorizable
Unlike equity markets where price-moving information is diffuse and hard to classify, sports information shocks are discrete and identifiable: injury reports, lineup announcements, weather changes, halftime adjustments. This makes jump-diffusion modeling empirically tractable in a way that's much harder in traditional finance.

### 7.3 Market Efficiency Is Testable
The martingale hypothesis is directly testable with prediction market data. If violations exist, they represent either genuine inefficiency (alpha opportunity) or a quantifiable risk premium. Either finding is publishable and actionable.

### 7.4 Cross-Sport Comparative Analysis
Does NFL line movement follow the same stochastic process as NBA line movement? Do player props behave differently from team-level markets? The ability to compare across sports and market types is unique to this setting and could yield generalizable results about prediction market microstructure.

### 7.5 Closed-Form or Near-Closed-Form Pricing
Under certain volatility specifications (particularly the logit-normal model), European option prices may have analytical solutions. This would make the pricing engine fast and the Greeks exact — a significant practical advantage over pure Monte Carlo approaches.

### 7.6 Novel Financial Product
If the pricing framework is sound and the platform prototype demonstrates viability, this could represent a genuinely new financial product category. Options on prediction market probabilities don't exist yet. The first rigorous framework for pricing them has both academic and commercial value.

---

## 8. Project Phases

### Phase 1: Data Infrastructure & Collection
Build a robust pipeline for collecting and storing historical prediction market probability paths. Extend the existing Kalshi polling infrastructure to capture high-frequency snapshots across all available sports markets. Design the database schema for efficient time-series queries.

**Deliverable:** A clean, queryable dataset of probability paths from market open to settlement across multiple sports and market types.

### Phase 2: Empirical Analysis & Model Selection
Conduct the empirical research agenda outlined in Section 6. Characterize the volatility function, test the martingale hypothesis, detect and model jumps, and compare across market types.

**Deliverable:** Empirical findings suitable for the research thesis. A fitted stochastic model (or family of models) for probability dynamics, with parameter estimates and goodness-of-fit metrics.

### Phase 3: Option Pricing Framework
Derive option pricing formulas under the selected model(s). Compute Greeks. Construct implied volatility surfaces. Develop both analytical (where possible) and numerical (Monte Carlo, PDE) pricing methods.

**Deliverable:** A mathematical pricing framework with proofs, a computational pricing engine, and a library of Greeks calculations.

### Phase 4: Platform Prototype
Build a web application that demonstrates the framework: visualize probability paths, display fitted models, price hypothetical options, show Greeks and vol surfaces. This serves as both a proof-of-concept and a potential product foundation.

**Deliverable:** A working web application with interactive visualizations and a real-time pricing engine.

---

## 9. Technical Foundation (Existing Assets)

The existing Kalshi codebase provides a significant head start:

- **Kalshi API client** (`kalshi_client/`) — a working wrapper around the Kalshi SDK supporting both demo and live environments, with methods for market data, trading, and portfolio management
- **Market data poller** (`backend/fetcher.py`) — a background task that polls Kalshi markets every 30 seconds and persists snapshots to PostgreSQL
- **Database schema** (`backend/database.py`) — async SQLAlchemy models for players, teams, games, game logs, and market snapshots with appropriate indexes
- **Statistical analysis** (`backend/analysis.py`) — scipy-based distribution fitting infrastructure
- **React dashboard** (`frontend/`) — a working React 19 + Vite + TypeScript frontend with charting (Recharts), data fetching (React Query), and interactive UI components

These components can be adapted and extended rather than built from scratch.

---

## 10. Key References & Related Literature

### Stochastic Processes
- Wright-Fisher diffusion: Ewens, W.J. *Mathematical Population Genetics* — foundational treatment of bounded diffusions on [0,1]
- Jacobi diffusion: Gourieroux, C. & Jasiak, J. — applications in finance for bounded processes
- Brownian bridge: Karatzas, I. & Shreve, S.E. *Brownian Motion and Stochastic Calculus*

### Option Pricing Theory
- Black, F. & Scholes, M. (1973) — foundational option pricing framework
- Merton, R.C. (1976) — jump-diffusion option pricing
- Heston, S. (1993) — stochastic volatility models

### Prediction Markets
- Wolfers, J. & Zitzewitz, E. — prediction market efficiency and information aggregation
- Manski, C.F. — interpretation of prediction market prices as probabilities
- Hanson, R. — logarithmic market scoring rules and automated market makers

### Market Microstructure
- Kyle, A.S. (1985) — informed trading and price impact
- Glosten, L. & Milgrom, P. (1985) — bid-ask spreads and adverse selection

---

*This document is a living reference. It will be updated as the project evolves, empirical findings emerge, and the mathematical framework is refined.*
