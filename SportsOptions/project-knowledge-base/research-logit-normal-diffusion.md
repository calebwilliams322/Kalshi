# Logit-Normal Diffusion for Modeling Bounded Processes on [0,1]

## 1. The Core Approach

### Setup

Model a probability process `p(t) ∈ (0,1)` by working in **logit space**, where standard Gaussian machinery applies.

**Definition.** The logit (log-odds) transform:

```
X(t) = logit(p(t)) = log(p(t) / (1 − p(t)))
```

This maps `(0,1) → (−∞, +∞)`. The inverse is the **sigmoid** (logistic) function:

```
p(t) = σ(X(t)) = 1 / (1 + e^{−X(t)})
```

Model `X(t)` as a standard diffusion on R:

- **Arithmetic Brownian Motion (ABM):** `dX = μ dt + σ_X dW`
- **Ornstein-Uhlenbeck (OU):** `dX = κ(θ − X) dt + σ_X dW`

and recover `p(t) = σ(X(t))`. Since `σ: R → (0,1)` is a smooth bijection, `p(t)` is automatically bounded in `(0,1)` for all time.

---

## 2. The Implied SDE for p(t) via Ito's Lemma

### Derivation

Let `p = f(X) = σ(X) = (1 + e^{−X})^{−1}`. The derivatives:

```
f'(X) = p(1−p)
f''(X) = p(1−p)(1−2p)
```

Apply **Ito's lemma** to `p = f(X)` where `dX = μ dt + σ_X dW`:

```
dp = f'(X) dX + (1/2) f''(X) (dX)²

dp = p(1−p)[μ + (σ_X²/2)(1−2p)] dt + σ_X p(1−p) dW
```

### Interpretation

**Volatility in probability space:**

```
σ_p(p) = σ_X · p(1−p)
```

This is a **parabolic** volatility function — zero at boundaries 0 and 1, maximal at `p = 1/2` where `σ_p = σ_X/4`. Highly intuitive for prediction markets: probabilities near certainty exhibit low absolute volatility, while 50/50 probabilities are most uncertain.

**Drift in probability space:**

```
μ_p(p) = p(1−p)[μ + (σ_X²/2)(1−2p)]
```

Two components:
1. `p(1−p)μ`: the "transformed" drift from logit space
2. `(σ_X²/2) p(1−p)(1−2p)`: an **Ito correction** term (convexity adjustment). Positive when `p < 1/2`, negative when `p > 1/2` — pushes `p` toward `1/2`. This is Jensen's inequality at work.

### The OU Case

If `dX = κ(θ − X) dt + σ_X dW`, then:

```
dp = p(1−p)[κ(θ − logit(p)) + (σ_X²/2)(1−2p)] dt + σ_X p(1−p) dW
```

Mean-reversion in logit space translates to mean-reversion toward `σ(θ)` in probability space.

---

## 3. Boundedness and the Logit as Natural Link

### Boundedness

`p(t) ∈ (0,1)` almost surely for all `t`. The boundaries 0 and 1 are **natural boundaries** in Feller's classification — unattainable in finite time, since reaching them requires `X → ∓∞`.

Near the boundaries:
- As `p → 0`: `σ_p ≈ σ_X · p → 0` (linearly)
- As `p → 1`: `σ_p ≈ σ_X · (1−p) → 0` (linearly)

### The Logit as Canonical Link

The logit is the **canonical link function** for the Bernoulli distribution in the exponential family. The natural parameter is `η = log(p/(1−p))`. Working in logit space is the "most natural" parameterization in an information-geometric sense.

---

## 4. Connection to Logistic Regression and GLMs

In a GLM for binary outcomes: `logit(p_i) = x_i^T β`. Our diffusion model is the **continuous-time stochastic analog**:

```
logit(p(t)) = X(t)    where X(t) is a diffusion on R
```

Connections:
- **State-space models with logit link**: Common in Bayesian statistics — discrete-time version of our ABM/OU specification
- **Dynamic logistic regression**: Add covariates `X(t) = z(t)^T β + Y(t)` where `Y` is a residual diffusion
- **Probit alternative**: Use `X = Φ^{−1}(p)` instead. Logit is preferred for (a) log-odds interpretation, (b) closed-form densities, (c) heavier tails

---

## 5. The Logit-Normal Distribution

### Definition

If `X ~ N(μ, σ²)`, then `p = σ(X)` has a **logit-normal distribution**: `p ~ LogitNormal(μ, σ²)`.

### Density

```
f(p; μ, σ²) = (1/(σ√(2π))) · (1/(p(1−p))) · exp(−(logit(p) − μ)² / (2σ²))
```

The factor `1/(p(1−p))` is the Jacobian of the logit transform.

### Moments

**The logit-normal has no closed-form moments.** This is a key practical disadvantage.

**Approximation (small σ):**

```
E[p] ≈ σ(μ) + (σ²/2) σ(μ)(1−σ(μ))(1−2σ(μ))
```

Shows Jensen's inequality correction: `E[p] ≠ σ(μ)` unless `μ = 0` or `σ = 0`.

**Probit approximation (MacKay 1992):**

```
E[σ(X)] ≈ σ(μ / √(1 + λ²σ²)),    λ² = π/8
```

### Shape Flexibility

- **Unimodal symmetric** (when `μ = 0`)
- **Unimodal skewed** (when `μ ≠ 0`)
- **Bimodal / U-shaped** (when `σ` is large) — mass near 0 and 1
- **Uniform-like** (appropriate `μ, σ`)

### Comparison to Beta Distribution

| Property | LogitNormal(μ, σ²) | Beta(α, β) |
|----------|-------------------|-------------|
| Support | (0,1) | (0,1) |
| Closed-form moments | No | Yes |
| Closed-form density | Yes (via Gaussian) | Yes |
| Conjugacy to Bernoulli | No | Yes |
| Natural for logit models | Yes | No |
| Bimodal shapes | Yes (large σ) | Yes (α, β < 1) |

**Key practical difference**: Logit-normal arises when uncertainty is additive in logit space (Gaussian shocks to log-odds). Beta arises in Bayesian updating of Bernoulli trials. For prediction markets where information arrives as "shocks to beliefs," the logit-normal is arguably more natural.

---

## 6. The Martingale Problem: Jensen's Inequality and Its Resolution

### This is the most important mathematical subtlety for pricing applications.

### The Problem

For risk-neutral pricing, `p(t)` must be a **martingale**: `E[p(T) | F_t] = p(t)`.

If `X` is a driftless ABM (martingale), then `p = σ(X)` is **NOT** a martingale (Jensen's inequality):

- When `p < 1/2` (X < 0): σ is convex, so `E[p(T)] > p(t)` — upward bias
- When `p > 1/2` (X > 0): σ is concave, so `E[p(T)] < p(t)` — downward bias

The effect pushes `E[p(T)]` toward 1/2 — "volatility drag" or "convexity effect."

### The Resolution: Making p(t) a Martingale

Set the drift of `dp` to zero. From the Ito's lemma result:

```
p(1−p)[μ_X + (σ_X²/2)(1−2p)] = 0
```

Since `p(1−p) > 0`:

```
μ_X(X) = −(σ_X²/2)(1 − 2σ(X)) = (σ_X²/2) tanh(X/2)
```

**The risk-neutral SDE for X(t) that makes p(t) a martingale:**

```
dX = (σ_X²/2) tanh(X/2) dt + σ_X dW
```

**Interpretation:** The drift pushes `X` away from zero (toward `±∞`, i.e., `p` toward 0 or 1) to counteract Jensen's inequality pulling `E[p]` toward 1/2.

- When `X > 0` (p > 1/2): drift is positive → pushes p toward 1
- When `X < 0` (p < 1/2): drift is negative → pushes p toward 0
- When `X = 0` (p = 1/2): drift is zero

**The resulting martingale SDE for p is simply:**

```
dp = σ_X p(1−p) dW
```

This is a beautiful and important result. The driftless probability process with `p(1−p)` volatility — essentially the **Wright-Fisher diffusion** — emerges naturally from enforcing the martingale constraint on a logit-normal model.

**Verification:** `p` is a local martingale, bounded in [0,1], hence a true martingale by bounded convergence.

---

## 7. Option Pricing

### The Complication

Under the martingale dynamics `dX = (σ_X²/2) tanh(X/2) dt + σ_X dW`, X(T) is **not** normally distributed (nonlinear drift). No exact Black-Scholes-like formulas.

### Approach 1: Approximate Normality (Small σ_X or Short T)

For small `σ_X² T`, approximate `X(T) | X(t) ≈ N(X(t), σ_X² τ)` where `τ = T − t`.

**Digital call price (approximate):**

```
P(p(T) > K) ≈ Φ((logit(p₀) − logit(K)) / (σ_X √τ))
```

Clean and intuitive: the probability that terminal probability exceeds K equals the probability that a Gaussian (the terminal logit) exceeds logit(K).

### Approach 2: Numerical Integration

Given `X(T) ≈ N(m, v²)`, the call price:

```
C = ∫_k^∞ [σ(x) − K] · (1/(v√(2π))) exp(−(x−m)²/(2v²)) dx
```

One-dimensional integral, extremely fast via Gauss-Hermite quadrature.

### Approach 3: Bachelier-like Formula

At leading order, `σ(X) ≈ p₀ + p₀(1−p₀)(X−m)`, giving:

```
C ≈ p₀(1−p₀) · σ_X√τ · [d·Φ(d) + φ(d)]
```

where `d = (p₀ − K) / (p₀(1−p₀)σ_X√τ)`. This is the Bachelier call price with effective volatility `σ_eff = p₀(1−p₀)σ_X`.

### Approach 4: Monte Carlo / PDE

For exact pricing under the full nonlinear dynamics:
- Simulate `dX = (σ_X²/2) tanh(X/2) dt + σ_X dW`, compute `p(T) = σ(X(T))`
- Or solve the pricing PDE with terminal condition `V(T, X) = g(σ(X))`

### Implied Volatility and Smile

Under the logit-normal model, the implied Bachelier vol for an option struck at K:

```
σ_implied(K) ≈ σ_X · K(1−K) · [adjustment]
```

The parabolic shape `K(1−K)` is the leading term. Options near `p = 0` or `p = 1` have low implied vol; options near `p = 0.5` have highest implied vol.

---

## 8. Advantages

1. **Automatic boundedness** — no barriers, truncation, or reflection needed
2. **Gaussian computational machinery** — Kalman filtering, MLE, simulation all in logit space
3. **Interpretability** — log-odds are natural in betting contexts. Unit change in X = multiplicative change in odds by factor e ≈ 2.718
4. **Flexible volatility structure** — parabolic `p(1−p)` is empirically reasonable
5. **Easy multivariate extension** — model `X(t)` as multivariate diffusion with correlation, apply sigmoid componentwise
6. **Calibration** — `σ_X` = volatility of log-odds, directly estimable from time series
7. **Connection to established theory** — bridges financial math, GLM statistics, information theory, population genetics

---

## 9. Disadvantages

1. **Martingale complication** — enforcing the martingale constraint introduces nonlinear drift in logit space, breaking Gaussianity
2. **No closed-form moments** — `E[p]`, `Var(p)` require numerical integration or approximation
3. **No closed-form option prices** — unlike Black-Scholes. One-dimensional numerical integration is fast but not elegant.
4. **Volatility distortion** — the `p(1−p)` shape is imposed by model structure, not freely estimated. May misfit if empirical vol differs.
5. **Boundary behavior may be too "soft"** — `p(1−p)` damping may understate volatility near 0 and 1 during rapid resolution
6. **Non-conjugacy** — logit-normal is not conjugate to Bernoulli (unlike Beta)
7. **Terminal distribution may be unrealistic** — for long horizons, can become very spread out

---

## 10. Applications

### Quantitative Finance / Prediction Markets
- Modeling Kalshi, Polymarket, PredictIt probabilities as stochastic processes
- Pricing derivatives on prediction market outcomes
- Risk management of prediction market portfolios

### Machine Learning / Bayesian Deep Learning
- GP classification: Gaussian process in logit space, squashed through sigmoid
- Variational autoencoders and Bayesian neural networks

### Compositional Data Analysis
- Aitchison (1986): logistic-normal for compositional data (vectors summing to 1)
- Used in geology, genomics (relative abundances), any field with proportion data

### Epidemiology
- Time-varying infection rates, vaccination coverage as latent Gaussian processes in logit space

---

## 11. Key Papers and References

### Foundational
1. **Aitchison, J. (1986).** *The Statistical Analysis of Compositional Data.* Chapman and Hall.
2. **Aitchison, J. and Shen, S.M. (1980).** "Logistic-normal distributions: Some properties and uses." *Biometrika*, 67(2), 261-272.
3. **Frederic, P. and Lad, F. (2008).** "Two Moments of the Logitnormal Distribution." *Communications in Statistics*, 37(7), 1263-1278.

### Stochastic Processes on [0,1]
4. **Karlin, S. and Taylor, H.M. (1981).** *A Second Course in Stochastic Processes.* Academic Press.
5. **Emmerich, C. (2007).** "Modelling Correlation as a Stochastic Process." Working paper.

### Prediction Markets
6. **Manski, C.F. (2006).** "Interpreting the Predictions of Prediction Markets." *Economics Letters*, 91(3), 425-429.
7. **Wolfers, J. and Zitzewitz, E. (2006).** "Interpreting Prediction Market Prices as Probabilities." NBER Working Paper.

### GLMs and Statistical Modeling
8. **McCullagh, P. and Nelder, J.A. (1989).** *Generalized Linear Models*, 2nd ed. Chapman and Hall.
9. **Gelman, A. et al. (2013).** *Bayesian Data Analysis*, 3rd ed. CRC Press.

### Machine Learning / Gaussian Processes
10. **Rasmussen, C.E. and Williams, C.K.I. (2006).** *Gaussian Processes for Machine Learning.* MIT Press.
11. **MacKay, D.J.C. (1992).** "The Evidence Framework Applied to Classification Networks." *Neural Computation.*

### Option Pricing
12. **Gatheral, J. (2006).** *The Volatility Surface.* Wiley.

### Population Genetics
13. **Ewens, W.J. (2004).** *Mathematical Population Genetics.* Springer.

---

## Key Summary Table

| Component | Formula |
|-----------|---------|
| Transform | `X = logit(p) = log(p/(1−p))`, `p = σ(X) = 1/(1+e^{−X})` |
| Latent SDE | `dX = μ_X dt + σ_X dW` |
| Implied SDE for p | `dp = p(1−p)[μ_X + (σ_X²/2)(1−2p)] dt + σ_X p(1−p) dW` |
| Martingale drift for X | `μ_X(X) = (σ_X²/2) tanh(X/2)` |
| Martingale SDE for p | `dp = σ_X p(1−p) dW` (driftless) |
| Volatility in p-space | `σ_p = σ_X · p(1−p)` (parabolic) |
| Terminal distribution (approx.) | `p(T) ~ LogitNormal(X(t), σ_X² τ)` |
| Digital call price (approx.) | `Φ((logit(p₀) − logit(K)) / (σ_X√τ))` |

### The Critical Insight

When you enforce the martingale constraint (required for option pricing), the logit-normal model produces **exactly the same SDE as the Wright-Fisher diffusion** in probability space:

```
dp = σ_X p(1−p) dW
```

The logit-normal framework is therefore best understood as a **computational and interpretive lens** on the Wright-Fisher/p(1−p) volatility structure, rather than a fundamentally different model. Its value lies in:
- Providing an intuitive parameterization (volatility of log-odds)
- Connecting to the Gaussian/GLM toolkit for estimation
- Offering approximate closed-form pricing via the Gaussian approximation in logit space
