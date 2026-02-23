# Martingale Theory and Risk-Neutral Pricing for Prediction Markets

---

## PART 1: MARTINGALE THEORY FOR PREDICTION MARKETS

### 1. Definition and Foundations

A stochastic process {X(t), t >= 0} adapted to a filtration {F_t} is a **martingale** if, for all t and s > 0:

```
E[X(t+s) | F_t] = X(t)
```

Three conditions must hold:
- **Adaptedness**: X(t) is measurable with respect to F_t
- **Integrability**: E[|X(t)|] < ∞ for all t
- **The martingale property**: conditional expectation of any future value equals the current value

**Intuition**: A martingale is a "fair game." Your best forecast of tomorrow's value is today's value. The process fluctuates, potentially wildly, but the fluctuations are unpredictable. No systematic tendency upward or downward conditional on available information.

The filtration F_t represents all information available at time t. In a prediction market, this includes all publicly available information. The martingale property says the price already incorporates all of this.

**Discrete-time**: If p_0, p_1, p_2, ... are prediction market prices:

```
E[p_{n+1} | p_0, p_1, ..., p_n] = p_n
```

Equivalently, defining Δ_n = p_{n+1} - p_n: `E[Δ_n | F_n] = 0`. Expected price change is zero.

---

### 2. Why Prediction Market Prices Should Be Martingales

**Step 1: Prices as probabilities.** In a binary contract paying $1 if event A occurs, the market price p(t) represents the aggregate probability assessment. In equilibrium with risk-neutral participants, p = q (true probability).

**Step 2: Conditional probabilities are martingales.** This is a mathematical fact, not an economic assumption. If ω ∈ {0, 1} is the outcome:

```
p(t) = P(ω = 1 | F_t)
```

Then by the **tower property** (law of iterated expectations):

```
E[p(t+s) | F_t] = E[E[ω | F_{t+s}] | F_t] = E[ω | F_t] = p(t)
```

The key step is the tower property: conditioning on less information "averages out" the finer conditioning. This is arguably the single most important identity in the entire framework.

**The economic content**: The tower property is purely mathematical. The economic claim is that market prices actually equal conditional probabilities — markets are efficient. If this holds, the martingale property is automatic.

---

### 3. The Martingale Convergence Theorem

**Theorem (Doob)**: If {X(t)} is a martingale bounded in L¹ (sup_t E[|X(t)|] < ∞), then X(t) converges almost surely to a random variable X_∞.

For prediction markets:
- p(t) ∈ [0, 1], so sup_t E[|p(t)|] ≤ 1
- Therefore p(t) converges a.s. as t → T
- Binary settlement forces p(T) ∈ {0, 1}

**Stronger result**: Since p(t) = E[ω | F_t] and ω ∈ {0, 1}:

```
p(t) → ω almost surely as t → T
```

The price converges to the truth.

**Rate of convergence**: The theorem guarantees convergence but says nothing about rate. The volatility function σ(p, t) encodes this temporal structure.

---

### 4. Doob's Martingale (Lévy's Upward Theorem)

The theoretical bedrock. Let ω be the binary outcome, {F_t} a filtration. Define:

```
M(t) = E[ω | F_t]
```

**Claim**: M(t) is a martingale.

**Proof**: For s > 0:

```
E[M(t+s) | F_t] = E[E[ω | F_{t+s}] | F_t] = E[ω | F_t] = M(t)
```

The second equality is the tower property. That is the entire proof.

**Why this matters**: If your model of p(t) is "the conditional probability given available information," then the martingale property is a theorem, not an assumption. Your modeling assumptions enter through:
1. **The filtration**: What information arrives, and when?
2. **The true probability measure**: What is P?
3. **Whether market prices actually equal E[ω | F_t]**: The efficiency assumption.

---

### 5. Implications for the SDE: Driftless Dynamics

Since p(t) is a martingale:

```
dp(t) = σ(p(t), t) dW(t)
```

**No drift term.** Compare to stock prices: `dS = μS dt + σS dW`. The stock has drift μ (expected return). The prediction market price has no drift.

**All modeling effort goes into σ(p, t).** Constraints:

1. **Boundary**: σ(0, t) = σ(1, t) = 0. Process must stay in [0, 1].
2. **Terminal**: σ(p, T) → 0. At settlement, no more uncertainty.
3. **Positivity**: σ(p, t) > 0 for p ∈ (0, 1) and t < T.

Canonical choices:
- **Wright-Fisher/Jacobi**: σ(p, t) = σ₀ · √(p(1−p)) · g(t)
- **Logit-normal**: Transform to x = logit(p), model dx = σ_x dW
- **Generalized**: σ(p, t) = σ₀ · p^α(1−p)^β · f(t)

---

### 6. Testing the Martingale Hypothesis Empirically

**Autocorrelation tests**: Compute autocorrelation of {Δp_t}. Under H₀, all ρ(k) should be zero. Use the **Ljung-Box Q-test**:

```
Q = n(n+2) Σ_{k=1}^K ρ̂(k)² / (n−k)  ~  χ²(K) under H₀
```

**Variance ratio test (Lo & MacKinlay, 1988)**: Under martingale:

```
VR(k) = Var(k-period return) / (k · Var(1-period return)) = 1
```

- VR(k) > 1: momentum/trending
- VR(k) < 1: mean reversion

**Runs test**: Count consecutive sequences of positive/negative changes. Too few runs = trending; too many = mean reversion.

**Regression-based**:

```
Δp_t = α + β₁Δp_{t−1} + β₂Δp_{t−2} + ... + ε_t
```

Under H₀: α = 0 and all β_i = 0. Include other predictors (volume, spread, time of day) for more powerful tests.

**Calibration tests**: Bucket prices into bins [0.1, 0.2), [0.2, 0.3), etc. Check whether the fraction resolving to 1 matches the bin midpoint.

---

### 7. When the Martingale Property Fails

Three explanations:

**A. Market Inefficiency** — Predictable, exploitable price movements. Examples: slow news incorporation, herding, stale prices in illiquid markets. Implies `dp = μ(p,t) dt + σ(p,t) dW` with μ ≠ 0 under P.

**B. Risk Premium** — Market is informationally efficient but prices ≠ true probabilities because participants demand risk compensation. `p_market = P(event | F_t) + risk premium`. Under P the process has drift; under Q it's still a martingale. The difference = market price of risk.

**C. Behavioral Biases**:
- **Favorite-longshot bias**: Low-probability events overpriced, high-probability underpriced
- **Anchoring**: Attachment to salient numbers (50%, round numbers)
- **Recency bias**: Overweighting recent information
- **Gambler's fallacy / hot hand**: Incorrect beliefs about sequential dependence

---

### 8. Submartingales and Supermartingales

**Submartingale**: E[p(t+s) | F_t] ≥ p(t). Upward drift. Market systematically underprices.

**Supermartingale**: E[p(t+s) | F_t] ≤ p(t). Downward drift. Market systematically overprices.

**Doob's Decomposition**: Any submartingale X_n = M_n + A_n where M is a martingale and A is predictable, non-decreasing.

**Quantifying drift**: The ratio λ = μ/σ is the Sharpe ratio. If economically significant after transaction costs, the martingale failure is exploitable.

---

### 9. Optional Stopping Theorem

**Theorem**: If {M_t} is a martingale and τ is a stopping time with E[τ] < ∞ (or M is bounded):

```
E[M_τ] = E[M_0]
```

**You cannot beat a fair game by choosing when to stop.** No matter how clever the stopping rule.

Since prediction market prices are bounded in [0,1], the theorem applies with minimal regularity concerns.

For **American-style options**: the discounted option price is a supermartingale under Q, and the optimal exercise boundary is the smallest supermartingale dominating the payoff.

---

### 10. Key References

- **Doob, J.L. (1953).** *Stochastic Processes.* Foundational treatment of martingale theory.
- **Williams, D. (1991).** *Probability with Martingales.* Outstanding introduction.
- **Durrett, R. (2019).** *Probability: Theory and Examples* (5th ed.). Standard graduate reference.
- **Manski, C.F. (2006).** "Interpreting the Predictions of Prediction Markets." *Economics Letters.*
- **Wolfers, J. & Zitzewitz, E. (2004).** "Prediction Markets." *J. Economic Perspectives.*
- **Page, L. & Clemen, R.T. (2013).** "Do Prediction Markets Produce Well-Calibrated Probability Forecasts?"
- **Snowberg, E. & Wolfers, J. (2010).** "Explaining the Favorite-Longshot Bias."

---

## PART 2: THE RISK-NEUTRAL MEASURE

### 1. Probability Measures: P vs Q

**The physical measure P** describes how the world actually evolves. Frequencies converge to P-probabilities over many trials.

**The risk-neutral measure Q** is an alternative probability measure that is:
1. **Equivalent** to P: Q(A) = 0 iff P(A) = 0
2. **Constructed** so that discounted tradeable asset prices are martingales under Q

**Why Q?** You don't need real-world probabilities to price derivatives — you only need risk-neutral probabilities. Derivative prices are determined by replication (no-arbitrage), not forecasting.

**Intuition**: Under Q, the probability of the event = market price. Q is "wrong" about the real world but "right" for pricing.

---

### 2. The Fundamental Theorem of Asset Pricing

**First FTAP**: A market is arbitrage-free iff there exists an equivalent martingale measure Q.

**Second FTAP**: The market is complete (every claim replicable) iff Q is unique.

**The pricing formula**:

```
V(t) = e^{−r(T−t)} · E^Q[H | F_t]
```

where H is the payoff at T.

---

### 3. Discounted Martingales Under Q

Under Q, discounted prices are martingales:

```
S(t) = e^{−r(T−t)} · E^Q[S(T) | F_t]
```

**For prediction markets** with contract paying 1 if event occurs:

```
p(t) = e^{−r(T−t)} · Q(event | F_t)
```

If r = 0: `p(t) = Q(event | F_t)`. Market price = Q-probability directly.

---

### 4. From P to Q: Girsanov's Theorem

**Under P**: `dp = μ(p,t) dt + σ(p,t) dW^P(t)`

**Market price of risk**: `θ(t) = μ(p(t),t) / σ(p(t),t)`

**Girsanov**: Define `W^Q(t) = W^P(t) + ∫₀ᵗ θ(s) ds` and Q via the Radon-Nikodym derivative:

```
dQ/dP |_{F_t} = Z(t) = exp(−∫₀ᵗ θ(s) dW^P(s) − ½∫₀ᵗ θ(s)² ds)
```

Then under Q: `dp = σ(p,t) dW^Q(t)` — the drift disappears.

**Critical point**: Girsanov changes the drift but **not the volatility**. σ(p,t) is the same under P and Q. Historical volatility estimation works for risk-neutral pricing.

---

### 5. The Traditional Finance Analog

| | Under P | Under Q |
|---|---|---|
| Stock | `dS = μS dt + σS dW^P` | `dS = rS dt + σS dW^Q` |
| Market price of risk | `θ = (μ − r) / σ` | |
| Drift changes | μ → r | |
| Volatility | **unchanged** | **unchanged** |

---

### 6. Risk-Neutral Pricing for Prediction Markets

#### Are prediction market prices already under Q?

For r = 0: `p(t) = Q(event | F_t)`. The market price IS the risk-neutral probability.

For r > 0: `p(t) = e^{−r(T−t)} · q(t)`. Small correction for time value of money.

#### What is the "risk-free rate"?

- **r = 0**: Natural for short-duration contracts or negligible capital lockup
- **Opportunity cost**: Money in prediction markets can't earn risk-free rate elsewhere
- **Practical**: For contracts < 30 days, r ≈ 0 is fine. For months-long futures, use Treasury rate.

#### When P = Q

If market is efficient AND r = 0, then P = Q. This means:
- Price under physical measure directly
- Historical vol = implied vol
- No risk premium

**Is this realistic?** Approximately yes, for many prediction market contracts, because:
- Sports events are **idiosyncratic** — uncorrelated with financial markets → no systematic risk premium
- **Two-sided markets** — no systematic supply/demand imbalance
- Empirical studies find prices are well-calibrated

**Breaks down when:**
- Events correlated with broad market (GDP, Fed decisions)
- Participation constraints create imbalances
- Markets dominated by biased participants

#### When P ≠ Q: The market price of risk

```
θ(t) = μ^P(p,t) / σ(p,t)
```

Represents: risk aversion of participants, liquidity premium, behavioral premium.

For option pricing: σ is the same under both measures, but drift differs.

---

### 7. Practical Pricing: The P ≈ Q Workflow

For most sports betting contracts:

**Step 1**: Verify P ≈ Q is reasonable:
- Short duration (< 30 days)? → r ≈ 0
- Idiosyncratic event? → no risk premium
- Liquid market? → no liquidity premium
- No empirical drift? → μ^P ≈ 0

If all yes: **price under the physical measure.**

```
C(t) = E[max(p(T_opt) − K, 0) | p(t)]
```

**Step 2**: Estimate σ(p, t) from historical data. Valid regardless of P vs Q.

**Step 3**: Compute expectation via analytical formulas, Monte Carlo, or PDE.

**Step 4**: Verify with put-call parity and boundary conditions.

---

### 8. When P ≠ Q Matters

- **Long-duration contracts**: With r = 5%, τ = 0.5 years → discount factor ≈ 0.975. A 2.5% correction.
- **Illiquid markets**: Bid-ask mechanics create effective drift
- **Known biases**: Favorite-longshot bias tells you about θ
- **Macro-correlated events**: Genuine risk premium expected

---

### 9. The Fundamental Pricing Formula

```
C(t) = e^{−r(T_opt − t)} · E^Q[h(p(T_opt)) | F_t]
```

Under P ≈ Q with r ≈ 0:

```
C(t) = E[h(p(T_opt)) | p(t)]
```

**Computation methods:**

**Analytical**: If transition density f(p_T | p_t) is known:

```
C(t) = ∫₀¹ h(p_T) · f(p_T | p_t) dp_T
```

**Monte Carlo**: Simulate N paths of `dp = σ(p,t) dW`, average payoffs.

**PDE**: Solve Kolmogorov backward equation:

```
∂V/∂t + ½σ(p,t)² ∂²V/∂p² = rV
```

with V(p, T) = h(p).

---

### 10. Key References

- **Harrison, J.M. & Kreps, D.M. (1979).** "Martingales and Arbitrage in Multiperiod Securities Markets." *J. Economic Theory*, 20, 381-408.
- **Harrison, J.M. & Pliska, S.R. (1981).** "Martingales and Stochastic Integrals in the Theory of Continuous Trading." *Stochastic Processes and Applications*, 11, 215-260.
- **Shreve, S.E. (2004).** *Stochastic Calculus for Finance II.* Springer. The standard masters-level textbook.
- **Delbaen, F. & Schachermayer, W. (1994).** "A General Version of the Fundamental Theorem of Asset Pricing." *Math. Annalen*, 300, 463-520.
- **Girsanov, I.V. (1960).** "On Transforming a Certain Class of Stochastic Processes." *Theory of Prob. and Applications*, 5, 285-301.
- **Manski, C.F. (2006).** "Interpreting the Predictions of Prediction Markets." *Economics Letters.*
- **Wolfers, J. & Zitzewitz, E. (2006).** "Interpreting Prediction Market Prices as Probabilities." NBER Working Paper.

---

## Decision Framework Summary

| Question | Answer | Implication |
|---|---|---|
| Is the event idiosyncratic? | Yes → P ≈ Q | Price under physical measure |
| | No → P ≠ Q | Need risk premium model |
| Is r·τ small? | Yes → ignore discounting | C = E[h(p_T)] |
| | No → discount | C = e^{−rτ} · E^Q[h(p_T)] |
| Is market liquid? | Yes → prices ≈ probabilities | Use market prices directly |
| | No → potential bias | Adjust for liquidity |
| Is there empirical drift? | No → martingale confirmed | Driftless model |
| | Yes → investigate | Risk premium vs. inefficiency |

**For the vast majority of sports betting contracts** — short duration, idiosyncratic, liquid — P ≈ Q with r ≈ 0 is well-justified. The primary modeling effort should focus on σ(p, t).
