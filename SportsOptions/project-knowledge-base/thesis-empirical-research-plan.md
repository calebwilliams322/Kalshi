# Thesis & Empirical Research Plan

## The Central Question

**How do prediction market probabilities behave as stochastic processes, and can we price options on them?**

This breaks into three layers:

1. **Empirical**: What do the dynamics actually look like in the data?
2. **Theoretical**: What mathematical model best describes those dynamics?
3. **Applied**: Given that model, how do you price derivatives on these processes?

---

## Part 1: Understanding the Conceptual Framework

### What We're Trying to Learn from the Data

When a Kalshi contract on "Lakers cover -5.5" moves from $0.55 to $0.62 over two hours, that price path contains information about:

- **How volatile are prediction market probabilities?** (the σ question)
- **Does volatility depend on the current probability level?** (is σ(p) = p(1-p), or something else?)
- **Does volatility depend on time-to-expiry?** (is there a function h(τ) that captures vol collapse?)
- **Are price changes unpredictable?** (the martingale question — is there drift?)
- **Are there jumps?** (do prices move continuously or sometimes gap?)

Each of these is a testable empirical question, and the answers determine which stochastic model to use and how to price options.

### Why These Questions Matter for Option Pricing

The entire option pricing problem reduces to knowing **one function**: σ(p, t) — how volatile the probability is at each price level and time point.

This is because:
- The volatility function σ is **the same under both the real-world measure P and the pricing measure Q** (Girsanov's theorem changes drift but not volatility)
- Therefore, everything you estimate from historical data about σ is directly usable for pricing
- The drift μ (if any) is interesting to know but doesn't affect option prices

This is the single most important practical fact in the framework: **your empirical work on σ directly feeds the pricing engine, regardless of whether the market is efficient or not.**

---

## Part 2: The Martingale Hypothesis

### What It Means

If p(t) is a martingale, then:

```
E[p(t + Δt) | everything known at time t] = p(t)
```

Price changes are unpredictable. There is no drift. The SDE is:

```
dp = σ(p, t) dW(t)    (no drift term)
```

### What It Means If It's TRUE (No Drift)

- The market is **informationally efficient** — prices fully reflect available information
- Prediction market prices ARE true conditional probabilities: p(t) = P(event | F_t)
- The real-world measure P and the pricing measure Q are approximately the same (P ≈ Q)
- You can price options directly from the physical measure — no measure change needed
- Historical volatility ≈ implied volatility
- **Implication for the thesis**: The modeling problem is purely about σ(p, t). The time-changed Wright-Fisher dp = σ₀ h(τ) √(p(1-p)) dW is the natural model.

### What It Means If It's FALSE (Drift Exists)

This is **more interesting, not a problem.** There are three possible explanations for drift, and distinguishing between them is a significant empirical contribution:

#### Explanation A: Market Inefficiency

If price changes are predictable AND exploitable (after transaction costs), the market is genuinely inefficient.

**What it looks like**: You can predict the direction of the next price move from observable information. For example:
- Prices systematically rise in the last hour before a game (people betting late)
- Prices overreact to news and then revert
- Prices are "stale" — they don't update after public information arrives

**What it means for the project**: There's alpha to be captured. The drift tells you the direction of mispricing. An options market on top of this would inherit the inefficiency — option prices would themselves be mispriced if you don't account for the drift.

**How to distinguish from risk premium**: Inefficiency should be exploitable in a trading strategy. If a simple strategy of "buy when the drift says up, sell when it says down" makes money after transaction costs, it's inefficiency.

#### Explanation B: Risk Premium

Even in an efficient market, prices can differ from true probabilities if participants demand compensation for bearing risk.

**What it looks like**: Systematic bias in one direction. For example:
- If people are risk-averse about their team losing, they might overpay for "my team wins" contracts — pushing the price above the true probability
- If holding a long position in a contract is uncomfortable (capital locked up, uncertainty), participants might demand a premium

**What it means for the project**: Prices are not pure probabilities but risk-adjusted probabilities. Under the physical measure P, there's drift (μ ≠ 0). Under the pricing measure Q, prices are still martingales (by construction). The gap μ/σ is the "market price of risk" — the Sharpe ratio of the prediction market contract.

**How to distinguish from inefficiency**: A risk premium is compensation for bearing genuine risk. It should:
- Be consistent with economic theory (risk-averse agents, correlated with consumption/wealth)
- Not be fully exploitable (after accounting for the risk you're bearing)
- Be persistent across similar markets

#### Explanation C: Behavioral Biases

Systematic cognitive errors by market participants:

**Favorite-longshot bias**: Events with low probability are overpriced (longshots overbet), events with high probability are underpriced (favorites underbet). This is extensively documented in horse racing and sports betting.
- In prediction market terms: contracts near p = 0.10 tend to settle at 0 more often than 10% would suggest, contracts near p = 0.90 settle at 1 more often than 90% would suggest
- The market price overstates the probability of unlikely events

**Anchoring**: Prices cluster around psychologically salient numbers (0.50, round numbers)

**Recency bias**: Overweighting recent game results vs. season-long track record

**What it means**: The drift has a specific structural pattern (not random). It depends on the probability level, not just time.

### What Drift Does NOT Affect

Critically, **drift does not affect the volatility function σ(p, t)**. Whether p(t) is a martingale or not:
- σ still needs to be estimated
- σ is still the same under P and Q
- σ still determines option prices
- The p(1-p) scaling hypothesis is still testable
- The h(τ) function for time-dependent vol is still estimable

This means the bulk of your empirical work (fitting σ) is valid regardless of the martingale question.

---

## Part 3: The Empirical Research Agenda

### Study 1: Testing the Martingale Hypothesis

**Question**: Are prediction market price changes unpredictable?

**Tests to run:**

**1a. Autocorrelation analysis**
- Compute the autocorrelation function of price changes Δp(t) = p(t) - p(t-1)
- Under H₀ (martingale): all autocorrelations ρ(k) = 0
- Ljung-Box Q-test for joint significance:
  ```
  Q = n(n+2) Σ ρ̂(k)² / (n-k)  ~  χ²(K) under H₀
  ```
- Do this separately for each data regime (pre-game, live, futures)
- Do this separately for each sport and market type

**1b. Variance ratio test (Lo & MacKinlay)**
- If p(t) is a martingale: Var(p(t+k) - p(t)) = k · Var(p(t+1) - p(t))
- Compute VR(k) = Var(k-period return) / (k · Var(1-period return))
- VR(k) = 1 → martingale (unpredictable)
- VR(k) > 1 → momentum (positive autocorrelation, trending)
- VR(k) < 1 → mean reversion (negative autocorrelation)
- Test at multiple horizons: k = 2, 5, 10, 20, 50
- This is especially interesting across data regimes — do live markets mean-revert while pre-game markets trend?

**1c. Predictive regression**
- Regress Δp(t) on lagged values and observable predictors:
  ```
  Δp(t) = α + β₁Δp(t-1) + β₂·volume(t-1) + β₃·spread(t-1) + β₄·time_to_expiry + ε
  ```
- Under H₀: α = 0, all β = 0
- Any significant predictor → martingale fails
- The volume and spread predictors are especially interesting: does high volume predict direction? Does a wide spread predict reversion?

**1d. Calibration test**
- Bucket all contract prices into deciles: [0.0, 0.1), [0.1, 0.2), ..., [0.9, 1.0]
- For each bucket, compute the fraction that actually settle at 1
- If prices are true probabilities: the fraction should match the bucket midpoint
- Deviation → prices are biased (not pure probabilities)
- This directly tests whether p(t) = P(event | F_t) or something else
- Plot the "calibration curve" — a 45-degree line means perfectly calibrated

**1e. Runs test**
- Count consecutive sequences of up-moves and down-moves
- Under H₀: number of runs follows a known distribution
- Too few runs → trending (momentum)
- Too many runs → mean reverting

**What to report:**
- Test statistics and p-values for each test, broken down by: sport, market type, data regime, probability level
- If the martingale fails: characterize the nature of the drift (trending vs. mean-reverting, level-dependent vs. time-dependent)
- Magnitude: is the drift economically significant? Compare μ to σ — if μ/σ (the Sharpe ratio) is tiny, the martingale is approximately true even if statistically rejected

---

### Study 2: Characterizing the Volatility Function σ(p, t)

**Question**: How does volatility depend on the probability level p and time-to-expiry τ?

This is the most important empirical study — σ determines option prices.

**Hypothesis**: σ(p, t) = σ₀ · g(p) · h(τ) with g(p) = p(1-p) and h(τ) = (τ/T)^α

**2a. The p-dependence: testing g(p) = p(1-p)**

Method:
1. Compute realized variance in short windows: RV(t) = Σ (Δp_i)² over each window
2. Bin observations by probability level p into buckets: (0.05, 0.15), (0.15, 0.25), ..., (0.85, 0.95)
3. Within each bucket, compute the average realized variance per unit time
4. Divide out the time-dependence (using h(τ) estimate from 2b, or restrict to a fixed time-to-expiry band)
5. Plot RV / Δt against p — should look like a parabola peaking at p = 0.5

Alternative specifications to test:
- g(p) = [p(1-p)]^β for some β (Wright-Fisher has β = 0.5, logit-normal has β = 1)
- g(p) = p^a (1-p)^b (asymmetric — maybe vol is higher for underdogs)
- Nonparametric g(p) estimated freely at each bin

Goodness-of-fit: compare the R² of each specification. Does p(1-p) actually fit better than p^a(1-p)^b?

**2b. The time-dependence: estimating h(τ)**

Method:
1. For each observation, compute the "de-p'd" volatility: RV(t) / (Δt · p(t)(1-p(t)))
2. This should equal σ₀² · h²(τ) where τ = T - t
3. Bin by time-to-expiry τ and compute average
4. Plot log(ĥ) vs log(τ) — if linear, the power law h(τ) = (τ/T)^α fits, and the slope is α

Key questions:
- What is α? (α = 0.5 is bridge-like, α = 1 is linear collapse, α > 1 is aggressive freeze)
- Is α the same across sports? Market types?
- Does α differ between pre-game and live regimes?
- Is the power law a good fit, or is there a different functional form?

**2c. Cross-sectional analysis**

Estimate σ₀ and α separately for each category and compare:

| Category | σ₀ (base vol) | α (collapse rate) |
|----------|:-------------:|:-----------------:|
| NBA moneyline | ? | ? |
| NBA spread | ? | ? |
| NBA player props | ? | ? |
| NBA futures | ? | ? |
| NFL moneyline | ? | ? |
| NFL spread | ? | ? |
| ... | ... | ... |

Are there systematic patterns? Does NBA have higher vol than NFL? Do spreads behave differently from moneylines?

**2d. Stochastic volatility check**

Is σ₀ constant, or does it vary randomly over time?
- Compute rolling estimates of σ₀ and test for time variation
- If σ₀ varies: need a stochastic volatility extension (e.g., σ₀(t) follows its own diffusion)
- This is a second-order effect — start with constant σ₀ and check residuals

---

### Study 3: Jump Detection and Characterization

**Question**: Do prediction market prices exhibit discontinuous jumps?

**3a. Barndorff-Nielsen & Shephard test**

- Compute realized variance: RV = Σ (Δp_i)²
- Compute bipower variation: BPV = (π/2) Σ |Δp_i| · |Δp_{i-1}|
- RV estimates total quadratic variation (diffusion + jumps)
- BPV estimates only the diffusion component
- Test statistic: z = (RV - BPV) / se → N(0,1) under H₀ of no jumps
- Reject → jumps exist

Do this separately for:
- Pre-game periods (jumps = injury reports, lineup changes)
- Live periods (jumps = scoring events)
- Different sports

**3b. Lee-Mykland test (localizing individual jumps)**

- For each price change, compute L_i = |Δp_i| / σ̂_i (standardized by local vol)
- Compare to Gumbel distribution critical values
- Identifies WHEN jumps happen and HOW BIG they are
- Output: list of (time, jump_size, p_value) for each detected jump

**3c. Correlate jumps with information events**

- Match detected jump times to known information events (injury reports, score changes, etc.)
- What fraction of detected jumps have an identifiable cause?
- What fraction of information events produce a detectable jump?
- What's the typical lag between information and price jump?
- How does jump size depend on information type?

**3d. Jump characterization**

For detected jumps, describe:
- **Size distribution**: How big are jumps? What's the distribution of |Δp_jump|?
- **State dependence**: Are jumps bigger when p is near 0.5 (high uncertainty)?
- **Time dependence**: Are jumps more frequent near game time?
- **Asymmetry**: Are upward jumps and downward jumps similar?
- **Clustering**: Do jumps beget more jumps? (Hawkes process dynamics)

---

### Study 4: Market Efficiency and the Favorite-Longshot Bias

**Question**: Are prediction market prices well-calibrated probabilities?

**4a. Calibration analysis**

- For all settled markets, record (final_price_before_settlement, outcome)
- Group by price bucket
- Compute empirical probability of outcome = 1 in each bucket
- Plot calibration curve: empirical_prob vs. market_price
- Perfect calibration = 45-degree line
- Favorite-longshot bias = S-curve that's too flat (longshots overpriced, favorites underpriced)

**4b. Profitability of bias-exploiting strategies**

If calibration reveals bias:
- Simulate a strategy that buys (sells) contracts that are underpriced (overpriced) relative to the calibration curve
- Compute returns net of transaction costs (bid-ask spread)
- Is the bias economically exploitable, or does the spread eat the alpha?

**4c. Drift direction analysis**

If the martingale test (Study 1) finds drift:
- Is the drift level-dependent? (i.e., does it depend on p?)
- Plot estimated drift μ̂(p) as a function of p
- If μ̂(p) > 0 for low p and μ̂(p) < 0 for high p → mean reversion / favorite-longshot correction
- If μ̂(p) < 0 for low p and μ̂(p) > 0 for high p → favorite-longshot bias being reinforced

---

### Study 5: Model Selection and Validation

**Question**: Which stochastic model best fits the data?

**5a. Candidate models**

| Model | SDE | Parameters | Properties |
|-------|-----|------------|------------|
| Time-Changed Wright-Fisher | dp = σ₀(τ/T)^α √(p(1-p)) dW | σ₀, α | Martingale, bounded, vol collapse |
| Jacobi | dp = κ(θ-p)dt + σ√(p(1-p)) dW | κ, θ, σ | Mean-reverting, bounded |
| Logit-Normal | d(logit p) = μ dt + σ_X dW | μ, σ_X | Gaussian in logit space |
| TC-WF + Jumps | dp = σ₀h(τ)√(p(1-p))dW + JdN | σ₀, α, λ, σ_J | Adds jump component |

**5b. Estimation methods**

For each model:
- **Maximum likelihood**: Use the transition density (known for WF and Jacobi via eigenfunction expansion) to compute the log-likelihood of observed price paths
- **Method of moments**: Match theoretical moments (mean, variance, autocovariance) to empirical moments
- **Quasi-MLE**: For models without closed-form densities, use Euler discretization likelihood

**5c. Model comparison**

- **AIC / BIC**: Penalize complexity. Does the Jacobi's extra parameters (κ, θ) improve fit enough to justify the complexity?
- **Likelihood ratio tests**: For nested models (e.g., WF is nested in Jacobi with κ = 0)
- **Out-of-sample prediction**: Fit on one set of markets, predict probability distributions on held-out markets, compare to realized outcomes
- **Residual analysis**: After fitting, do the standardized residuals look like white noise? If not, what structure remains?

**5d. Regime-specific fits**

The best model may differ by regime:
- Pre-game: maybe Wright-Fisher with slow vol collapse
- Live: maybe Wright-Fisher + jumps (scoring events cause discontinuities)
- Futures: maybe Jacobi (mean-reversion toward a "consensus" probability)

---

## Part 4: From Empirical Results to Option Pricing

### The Pricing Pipeline

Once the empirical work identifies the best model and estimates its parameters:

1. **Specify σ(p, t)** from the fitted model (e.g., σ₀ · (τ/T)^α · √(p(1-p)))
2. **Check if P ≈ Q** — for short-duration idiosyncratic sports events, this should hold
3. **Price European options** using:
   - Transition density integration (analytical, using eigenfunction expansion)
   - Monte Carlo simulation of the fitted SDE
   - PDE solution (Kolmogorov backward equation)
4. **Compute Greeks** (delta, gamma, theta, vega)
5. **Build the implied volatility surface** — parameterized by strike K, option expiry T_opt, and event expiry T_event
6. **Validate** with put-call parity and boundary checks

### Novel Contributions

The thesis would contribute:

1. **First systematic empirical characterization** of prediction market probability dynamics as stochastic processes — the σ(p, t) function fitted across sports and market types
2. **First martingale efficiency test** applied specifically to Kalshi sports markets
3. **First option pricing framework** for derivatives on prediction market probabilities
4. **First implied volatility surface** for probability processes — a three-dimensional object (moneyness × option expiry × event expiry) that has never been mapped
5. **Empirical test of the Wright-Fisher diffusion** as a model for real-world prediction market data (a cross-pollination from population genetics)
6. **Jump detection and categorization** in sports prediction markets — connecting detected jumps to specific information events

---

## Part 5: Thesis Structure (Draft Outline)

### Chapter 1: Introduction
- The idea: options on prediction market lines
- Why it's novel
- Contribution overview

### Chapter 2: Mathematical Framework
- Bounded stochastic processes on [0,1]
- The martingale property and its implications
- Risk-neutral pricing for prediction markets (P vs Q)
- Candidate models (Wright-Fisher, Jacobi, logit-normal, time-changed WF)

### Chapter 3: Data and Methodology
- Kalshi platform and data description
- Data collection pipeline
- Sample construction (sports, market types, time periods)
- Statistical methodology for each empirical study

### Chapter 4: Empirical Results
- Study 1: Martingale hypothesis tests
- Study 2: Volatility function estimation
- Study 3: Jump detection
- Study 4: Calibration and bias analysis
- Study 5: Model selection

### Chapter 5: Option Pricing Framework
- Pricing under the time-changed Wright-Fisher
- The pricing PDE and its solution
- Greeks and sensitivities
- The implied volatility surface

### Chapter 6: Platform Prototype
- Architecture overview
- Real-time pricing engine
- Visualization of vol surfaces and probability paths
- Demo of hypothetical option markets

### Chapter 7: Conclusion
- Summary of findings
- Limitations and future work
- Commercial viability discussion

---

## Appendices

### Appendix A: Stochastic Process Reference
- Wright-Fisher diffusion properties
- Jacobi diffusion properties
- Eigenfunction expansions
- Transition density formulas

### Appendix B: Proofs
- Martingale property under time change
- Option pricing PDE reduction
- Put-call parity for probability options

### Appendix C: Data Documentation
- Database schema
- Collection methodology
- Sample statistics
