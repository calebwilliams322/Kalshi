# Modified Brownian Bridge & Jump-Diffusion Extensions: Research Summary

---

# PART 1: MODIFIED BROWNIAN BRIDGE

## 1. Standard Brownian Bridge Definition

The Brownian bridge is a Brownian motion conditioned to arrive at a specific endpoint. From value A at time 0 to value B at time T:

```
dX(t) = (B − X(t))/(T − t) dt + dW(t),    X(0) = A
```

Explicit construction from standard Brownian motion:

```
X(t) = A(1 − t/T) + B(t/T) + (W(t) − (t/T)W(T))
```

The drift `(B − X(t))/(T − t)` acts as a "pulling force" that becomes infinitely strong as `t → T`, ensuring arrival at B.

## 2. Key Properties

**Transition density.** Conditional distribution of X(s) given X(t) = x (for t < s < T) is Gaussian:

```
X(s) | X(t) = x  ~  N(x + (B − x)(s − t)/(T − t),  (s − t)(T − s)/(T − t))
```

**Marginal distribution.** At time t with X(0) = A:

```
X(t) ~ N(A + (B − A)(t/T),  t(T − t)/T)
```

**Volatility collapse.** Marginal variance `t(T − t)/T` peaks at `t = T/2` and collapses to zero as `t → T`. The process becomes increasingly deterministic near expiry.

**Covariance structure.** For `0 ≤ s ≤ t ≤ T`:

```
Cov(X(s), X(t)) = s(T − t)/T
```

## 3. Adaptation for Prediction Markets: Mixture of Bridges

In a prediction market, the endpoint is **random** — either 0 or 1, not known in advance.

**The mixture framework** models the price as a probabilistic mixture of two bridges:
- **Bridge to 1** (event occurs): X₁(t) from p(0) to B = 1
- **Bridge to 0** (event doesn't occur): X₀(t) from p(0) to B = 0

Let θ be the Bernoulli random variable for the true outcome (θ = 1 with probability π).

## 4. Mathematical Formulation

**Conditional dynamics.** Given outcome θ = b (where b is 0 or 1):

```
dp(t) = (b − p(t))/(T − t) dt + σ dW_b(t)
```

**Posterior probability.** From the observer's perspective:

```
π(t) = P(θ = 1 | F_t)
```

Updated via Bayesian filtering using transition densities of the two bridges.

**The observed drift.** Under the observation filtration:

```
E[dp(t) | F_t] = (π(t) − p(t))/(T − t) dt
```

**Key result:** If the market is efficient and `p(t) = π(t)`, the observed drift vanishes and the price is a **martingale**. This is consistent with the efficient market hypothesis.

**Canonical form for the probability process:**

```
dπ(t) = π(t)(1 − π(t)) / (σ√(T − t)) · dW̃(t)
```

This is the fundamental equation for a probability process derived from a mixture of bridges. The diffusion coefficient `π(1−π)/√(T−t)`:
- Peaks at p = 1/2 (maximum uncertainty)
- Vanishes at p = 0 and p = 1
- Increases as t → T (individual signals become more decisive near expiry)
- But total remaining variance still collapses to zero

## 5. Volatility Structure

**Effective volatility:**

```
σ_eff(p, t) = p(1 − p) · g(t)
```

where `g(t) ~ 1/√(T − t)` in the Gaussian bridge mixture.

**Empirical predictions:**
- Higher instantaneous volatility for contracts near p = 0.5
- Volatility increases as time-to-expiry shrinks (conditional on p staying away from boundaries)
- Total remaining price variance shrinks to zero at expiry

## 6. Strengths

1. **Natural convergence to {0,1}** — bridge structure guarantees endpoint arrival
2. **Well-understood mathematics** — closed-form transition densities, known covariance
3. **Time-dependent volatility** — built-in `(T−t)` scaling for vol collapse
4. **Bayesian interpretation** — price = posterior probability being updated by information
5. **Martingale property** — under efficient market identification `p(t) = π(t)`
6. **Analytical tractability** — many quantities have closed or semi-closed form

## 7. Limitations

1. **Mixture complexity** — latent variable (true outcome) complicates estimation
2. **Boundary violations** — Gaussian bridges can go negative or exceed 1 at intermediate times
3. **Continuous paths only** — cannot capture discrete information shocks
4. **Homogeneous information arrival** — assumes continuous, uniform information flow
5. **Parameter stationarity** — different game phases may need different volatility

## 8. Applications

**Information-based asset pricing.** The Brody-Hughston-Macrina (BHM) framework explicitly models asset prices as mixtures of bridges. Their "information-based" approach uses bridge processes to represent information flow about future cash flows — directly applicable to prediction markets.

**Credit risk.** Default probability models use bridge-mixture processes bounded on [0,1] converging to {0,1} (Brody, Hughston, Macrina 2007, 2008).

**Sports betting.** Joshi (2015) applied bridge-type models to in-play sports betting odds, showing the mixture-of-bridges framework captures empirical dynamics reasonably well.

## 9. Connection to Doob's h-Transform

The Brownian bridge has a deep connection to **Doob's h-transform**, which conditions a Markov process on a future event.

Given a Markov process X with transition density p(s,x;t,y) and a harmonic function h(t,x), the h-transform defines a new process with density:

```
p^h(s,x; t,y) = (h(t,y)/h(s,x)) · p(s,x; t,y)
```

For the Brownian bridge, use `h(t,x) = p(t,x; T,B)` (transition density to endpoint B). This recovers the bridge drift `(B − X)/(T − t)`.

**For the mixture model:** Use:

```
h(t,x) = π · p(t,x; T,1) + (1 − π) · p(t,x; T,0)
```

The h-transformed process drift becomes:

```
μ^h(t,x) = (π(t,x) − x)/(T − t)
```

where `π(t,x)` is the posterior probability. This provides rigorous mathematical foundation for the mixture approach.

## 10. Key References

1. **Doob, J.L. (1957).** "Conditional Brownian motion and the boundary limits of harmonic functions." *Bull. Soc. Math. France*, 85, 431-458.
2. **Brody, D.C., Hughston, L.P., and Macrina, A. (2007).** "Beyond Hazard Rates: A New Framework for Credit-Risk Modelling." *Advances in Mathematical Finance*, Birkhauser.
3. **Brody, D.C., Hughston, L.P., and Macrina, A. (2008).** "Information-based asset pricing." *Int. J. Theoretical and Applied Finance*, 11(1), 107-142.
4. **Karatzas, I. and Shreve, S.E. (1991).** *Brownian Motion and Stochastic Calculus*, 2nd ed., Springer.
5. **Macrina, A. (2006).** "An information-based framework for asset pricing." PhD thesis, King's College London.
6. **Revuz, D. and Yor, M. (1999).** *Continuous Martingales and Brownian Motion*, 3rd ed., Springer.

---

# PART 2: JUMP-DIFFUSION EXTENSIONS

## 1. Merton's Jump-Diffusion Model (1976)

**Original formulation** for stock price S(t):

```
dS(t)/S(t) = (μ − λκ) dt + σ dW(t) + J dN(t)
```

where:
- N(t) is a Poisson process with intensity λ
- J is the random jump size, log(1 + J) ~ N(γ, δ²)
- κ = E[J] is the expected jump size
- The `−λκ` term compensates for expected jump contribution

**Option pricing formula:**

```
C = Σ_{n=0}^∞ (e^{−λ'τ}(λ'τ)^n / n!) · C_BS(S, K, r_n, σ_n, τ)
```

A Poisson-weighted sum of Black-Scholes prices, each adjusted for n jumps.

## 2. Adaptation for Bounded Processes on [0,1]

```
dp(t) = μ(p,t) dt + σ(p,t) dW(t) + J(p,t) dN(t)
```

**Critical constraints:**
1. p(t) must remain in [0,1]
2. p(T) must be in {0, 1}
3. Martingale condition: `μ(p,t) + λ(p,t) · E[J(p,t)] = 0`

## 3. Ensuring Jumps Respect [0,1] Boundaries

### Approach A: Truncated Jump Sizes

```
J(p,t) = min(1 − p, J⁺) · 1_{J*>0} + max(−p, J⁻) · 1_{J*<0}
```

Simple but truncation introduces asymmetry and complicates martingale condition.

### Approach B: Logit-Space Jumps (Recommended)

Transform to logit space `ℓ(t) = log(p/(1−p))`, model jumps there:

```
dℓ(t) = μ̃(ℓ,t) dt + σ̃(ℓ,t) dW(t) + J̃ dN(t)
```

where J̃ can be any real-valued random variable (e.g., normal). Then `p(t) = sigmoid(ℓ(t))` is automatically in (0,1).

The jump in p when ℓ jumps by J̃:

```
Δp = sigmoid(ℓ⁻ + J̃) − sigmoid(ℓ⁻)
```

**Advantages:** Boundaries automatically respected, standard theory applies in logit space, normal logit jumps = multiplicative odds ratio changes.

**Disadvantage:** Process never exactly reaches {0,1}.

### Approach C: State-Dependent Jump Sizes

```
J = Z · p(1 − p) · h(t)
```

where Z is standardized (mean zero for martingale). The p(1−p) factor ensures small jumps near boundaries.

### Approach D: Beta-Distributed Jump Targets

Post-jump value: `p⁺ ~ Beta(p/φ, (1−p)/φ)` where φ > 0 is jump dispersion.

This has mean p (martingale condition) and variance `p(1−p)/(1 + 1/φ)`. Naturally bounded on [0,1].

## 4. Time-Dependent Jump Intensity

**Pre-event ramp-up:**

```
λ(t) = λ₀ + λ₁/τ^α    (τ = T − t, α ∈ (0,1))
```

More information arrives near game time.

**State dependence:**

```
λ(p,t) = λ(t) · (1 + η · 4p(1−p))
```

Information shocks have more impact when uncertainty is high (near p = 0.5).

**Hawkes process (self-exciting):**

```
λ(t) = λ₀ + Σ_{t_i < t} α · e^{−β(t − t_i)}
```

Captures clustering of information shocks (one goal triggers more action).

## 5. Jump Size Distributions for Bounded Domains

| Distribution | Domain | Notes |
|---|---|---|
| **Beta** (post-jump targets) | [0,1] | Very flexible, natural martingale condition |
| **Truncated normal** (jump sizes) | [−p, 1−p] | Simple but asymmetric truncation |
| **Logit-normal** (via logit transform) | (0,1) implied | Unimodal, smooth, naturally bounded |
| **Kumaraswamy** | [0,1] | Closed-form CDF, approximates Beta |
| **Discrete** (score-based) | Finite set | For sport-specific events (goals, touchdowns) |

## 6. Impact on Option Pricing

For options on prediction market prices under jump-diffusion:

```
V(p,t) = E^Q[g(p(T')) | p(t) = p]
```

**With logit-space jumps (Poisson-Gaussian mixture):**

```
V(p,t) = Σ_{n=0}^∞ (e^{−λτ}(λτ)^n / n!) · V_n(p,t)
```

where each V_n involves convolution of diffusive transition density with n normal jumps. Semi-closed form in logit space.

**Implied volatility effects:**
- **Smile:** Jumps create excess kurtosis → smile
- **Skew:** Asymmetric jumps → skew
- **Term structure:** Short-dated options more sensitive to jumps

## 7. Empirical Jump Detection Methods

### Barndorff-Nielsen and Shephard (BN-S) Test

**Realized variance:**
```
RV = Σ (Δp_i)²    →    estimates total quadratic variation (diffusion + jumps)
```

**Bipower variation:**
```
BPV = (π/2) Σ |Δp_i| · |Δp_{i−1}|    →    estimates continuous variance only
```

**Test:** `RV − BPV` consistently estimates jump variation. Standardized test statistic is asymptotically N(0,1) under no-jump null.

### Lee and Mykland (L-M) Test

Identifies **individual jump times** by computing standardized returns:

```
L_i = |Δp_i| / σ̂_i
```

where σ̂_i is local bipower volatility. Compare against Gumbel distribution critical values. **Localizes jumps in time**, providing times and approximate sizes.

### Other Methods

- **Ait-Sahalia and Jacod (2009):** Power variation ratio at different frequencies
- **Jiang and Oomen (2008):** Swap variance approach, robust to microstructure noise

## 8. Why Jumps Matter for Sports Prediction Markets

**Discrete events causing jumps:**
- Goals/scores: 15-40% probability shift in soccer
- Injury reports: 5-20% shift within seconds
- Lineup changes: significant pre-game repricing
- Red cards/ejections: fundamental game dynamic change
- Weather changes, regulatory announcements

**Modeling implications:**
1. Pure diffusion underestimates large move probability → inadequate risk
2. Market makers need wider spreads during high-jump-intensity periods
3. Jump risk cannot be continuously hedged
4. Models without jumps overestimate diffusion vol to compensate

**Concrete example (soccer):**
- Pre-game: p = 0.45 (home win)
- Minute 23, home scores: p jumps 0.45 → 0.68 (+0.23)
- Smooth diffusion between events
- Minute 71, away equalizes: p jumps 0.62 → 0.38 (−0.24)
- Injury time, home scores: p jumps 0.42 → 0.89, converges to 1.0

## 9. Key References

1. **Merton, R.C. (1976).** "Option Pricing When Underlying Stock Returns Are Discontinuous." *J. Financial Economics*, 3(1-2), 125-144.
2. **Barndorff-Nielsen, O.E. and Shephard, N. (2004).** "Power and Bipower Variation with Stochastic Volatility and Jumps." *J. Financial Econometrics*, 2(1), 1-37.
3. **Barndorff-Nielsen, O.E. and Shephard, N. (2006).** "Econometrics of Testing for Jumps." *J. Financial Econometrics*, 4(1), 1-30.
4. **Lee, S.S. and Mykland, P.A. (2008).** "Jumps in Financial Markets." *Review of Financial Studies*, 21(6), 2535-2563.
5. **Kou, S.G. (2002).** "A Jump-Diffusion Model for Option Pricing." *Management Science*, 48(8), 1086-1101.
6. **Ait-Sahalia, Y. and Jacod, J. (2009).** "Testing for Jumps in a Discretely Observed Process." *Annals of Statistics*, 37(1), 184-222.
7. **Duffie, D., Pan, J., and Singleton, K. (2000).** "Transform Analysis and Asset Pricing for Affine Jump-Diffusions." *Econometrica*, 68(6), 1343-1376.
8. **Cont, R. and Tankov, P. (2004).** *Financial Modelling with Jump Processes.* Chapman & Hall/CRC.
9. **Hawkes, A.G. (1971).** "Spectra of Some Self-Exciting and Mutually Exciting Point Processes." *Biometrika*, 58(1), 83-90.

---

## Synthesis: Hybrid Model

The two frameworks complement each other naturally:

| Feature | Modified Brownian Bridge | Jump-Diffusion |
|---|---|---|
| Path continuity | Continuous | Piecewise continuous |
| Convergence to {0,1} | Built-in | Requires additional mechanism |
| Vol collapse | Natural via (T−t) | Must be imposed |
| Information shocks | Cannot capture | Naturally captured |
| Tractability | High (Gaussian) | Moderate (Poisson-Gaussian) |
| Boundary respect | Requires care | Requires care |
| Bayesian interpretation | Direct | Indirect |

**Recommended hybrid:**

```
dp(t) = (π(t) − p(t))/(T − t) dt + p(t)(1 − p(t))/√(T − t) dW(t) + J(p,t) dN(t)
```

Combines natural convergence and vol structure from the bridge with discrete shock modeling from jumps.
