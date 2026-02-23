# Time-Changed Wright-Fisher Diffusion: Research Summary

## The Model

```
dp(t) = σ₀ h(T − t) √(p(t)(1 − p(t))) dW(t),    p(0) = p₀ ∈ (0,1)
```

where h(T − t) is a deterministic function controlling how volatility scales with time-to-expiry.

---

## 1. Time-Changed Stochastic Processes — General Theory

### 1.1 Definition

A **time change** is a family {τ(s)} of stopping times that is a.s. increasing and right-continuous. Given a process X(t), the time-changed process is Y(s) = X(τ(s)).

**Deterministic time changes**: τ(s) = f(s) for some deterministic increasing function. If f is absolutely continuous with density f'(s) = g(s):

```
τ(s) = ∫₀ˢ g(u) du
```

g(s) is the instantaneous "speed" of the clock at calendar time s.

**Key property**: A deterministic time change of a martingale is always a martingale (with respect to the time-changed filtration). This follows directly from the tower property.

### 1.2 The Dambis-Dubins-Schwarz Theorem

**Theorem**: Let M(t) be a continuous local martingale with M(0) = 0 and ⟨M⟩_∞ = ∞ a.s. Define τ(s) = inf{t ≥ 0 : ⟨M⟩_t > s}. Then B(s) := M(τ(s)) is a standard Brownian motion.

**Equivalently**: M(t) = B(⟨M⟩_t). **Every continuous local martingale is a time-changed Brownian motion**, where the time change is the quadratic variation.

### 1.3 How Time Changes Affect the SDE

If dX = μ(t,X) dt + σ(t,X) dW and τ(s) = ∫₀ˢ g(u) du, then Y(s) = X(τ(s)) satisfies:

```
dY(s) = μ(τ(s), Y(s)) g(s) ds + σ(τ(s), Y(s)) √(g(s)) dW̃(s)
```

**For driftless SDEs** (pure martingales):

```
dX = σ(t,X) dW  →  dY = σ(τ(s), Y) √(g(s)) dW̃
```

The time change only multiplies the diffusion coefficient by √(g(s)). The martingale property is preserved.

### 1.4 Monroe's Theorem

**Every semimartingale is a time-changed Brownian motion** (including discontinuous ones). The time change need not be strictly increasing — flat spots correspond to jumps. Primarily theoretical interest for our application.

---

## 2. Deterministic Time Change for Wright-Fisher

### 2.1 Construction

Starting from the standard Wright-Fisher `dp̄ = √(p̄(1−p̄)) dW̄(θ)`, we introduce the time change:

```
dp(t) = σ₀ h(T−t) √(p(t)(1−p(t))) dW(t)
```

### 2.2 The Effective Time

Define the **effective time** (operational time):

```
Θ(t) = σ₀² ∫₀ᵗ h²(T − s) ds
```

Then **p(t) = p̄(Θ(t))** where p̄ is a standard Wright-Fisher with unit coefficient.

The effective time is a reparameterization of the time axis. The process evolves fast when h is large (far from expiry) and slow when h is small (near expiry).

**Total effective time** over the contract's life:

```
Θ(T) = σ₀² ∫₀ᵀ h²(u) du
```

### 2.3 Volatility Collapse

If h(0) = 0, instantaneous volatility → 0 as t → T. The process "freezes" approaching resolution. The rate of collapse is controlled by h.

---

## 3. Candidate Functions for h(τ)

### 3.1 Square Root: h(τ) = √τ

```
dp = σ₀ √(T−t) √(p(1−p)) dW
```

- Effective time: Θ(T) = σ₀²T²/2
- Collapse rate: moderate (√τ)
- **Bridge-like behavior**: incremental variance scales linearly with time-to-expiry, matching Brownian bridge scaling
- Most "action" happens early in the market's life

### 3.2 Power Law: h(τ) = τ^α (Recommended Starting Point)

```
dp = σ₀ (T−t)^α √(p(1−p)) dW
```

- Effective time: Θ(T) = σ₀² T^{2α+1} / (2α+1)
- **α controls collapse rate**:
  - α = 1/2: square root (moderate)
  - α = 1: linear (faster)
  - α > 1: superlinear (aggressive freeze)
  - 0 < α < 1/2: sublinear (gentle)

**Normalized form** (recommended): h(τ) = (τ/T)^α so that h(T) = 1

**Empirical estimation**: Plot log(ĥ) vs log(τ), slope = α̂. Where:

```
ĥ(τ) = realized_vol(t) / (σ₀ √(p(t)(1−p(t))))
```

### 3.3 Exponential Collapse: h(τ) = e^{−λ/τ}

- As τ → 0: h → 0 **extremely fast** (faster than any power law)
- As τ → ∞: h → 1 (approximately standard Wright-Fisher)
- Creates a "soft cutoff" — standard behavior until τ ≈ O(λ), then precipitous freeze
- Good for markets with a distinct "resolution window"

### 3.4 Comparison

| Function | Collapse Rate | Total Θ(T) | Parameters | Interpretability |
|----------|--------------|-------------|------------|------------------|
| τ^{1/2} | Moderate | σ₀²T²/2 | σ₀ | Bridge-like |
| (τ/T)^α | Tunable | σ₀²T/(2α+1) | σ₀, α | Power law, estimable |
| e^{−λ/τ} | Very fast | Finite, complex | σ₀, λ | Cutoff threshold |

**Recommendation**: Start with h(τ) = (τ/T)^α. Single shape parameter α is directly interpretable and estimable. If log-log plot of ĥ vs τ is not linear, consider piecewise power law or exponential form.

---

## 4. Properties of the Time-Changed Model

### 4.1 Martingale Property (Preserved)

**Theorem**: The process p(t) is a martingale on [0, T], provided ∫₀ᵀ h²(T−s) ds < ∞.

**Proof**: No drift term. The stochastic integral is L²-bounded since:

```
E[∫₀ᵀ σ₀² h²(T−s) p(s)(1−p(s)) ds] ≤ (σ₀²/4) ∫₀ᵀ h²(T−s) ds < ∞
```

using p(1−p) ≤ 1/4. Therefore it's a true martingale, not just a local martingale.

**Why deterministic time changes preserve martingales**: If E[X(t)|F_s] = X(s) and τ is deterministic with τ(s₁) ≤ τ(s₂):

```
E[Y(s₂)|G_{s₁}] = E[X(τ(s₂))|F_{τ(s₁)}] = X(τ(s₁)) = Y(s₁)
```

No stochastic calculus needed — just the tower property.

### 4.2 Boundedness on [0,1]

The diffusion coefficient σ₀ h(T−t) √(p(1−p)) vanishes at p = 0 and p = 1. Both boundaries are exit (absorbing). The time-dependent prefactor h doesn't change boundary classification — that's determined by local behavior of p(1−p) near boundaries.

### 4.3 Total Quadratic Variation

```
⟨p⟩_T = ∫₀ᵀ σ₀² h²(T−t) p(t)(1−p(t)) dt  ≤  Θ(T)/4
```

Bounded and finite whenever the effective time is finite.

### 4.4 Transition Densities via Time Substitution

**This is the key computational advantage.** Since p(t) = p̄(Θ(t)):

```
q_p(s, x; t, y) = q̄(Θ(t) − Θ(s); x, y)
```

We don't solve a new PDE with time-dependent coefficients. We evaluate the **known** Wright-Fisher transition density at the effective time increment ΔΘ = Θ(t) − Θ(s).

**Explicit form** (Legendre polynomial expansion):

```
q̄(θ; x, y) = Σ_{n=0}^∞ e^{−n(n+1)θ/2} (2n+1) Pₙ(2x−1) Pₙ(2y−1)
```

Under time change, replace θ with Θ(t) − Θ(s).

For the power law h(τ) = (τ/T)^α:

```
Θ(T) − Θ(t) = σ₀²/T^{2α} · (T−t)^{2α+1} / (2α+1)
```

A simple closed-form expression plugged into standard Wright-Fisher formulas.

---

## 5. Option Pricing

### 5.1 European Options

Price at time t:

```
V(t, p) = E[Φ(p(T)) | p(t) = p]
```

Using the transition density:

```
V(t, p) = ∫₀¹ Φ(y) q̄(Θ(T) − Θ(t); p, y) dy + boundary terms
```

### 5.2 The PDE Reduction (Key Result)

The pricing PDE with time-dependent coefficients:

```
∂V/∂t + ½ σ₀² h²(T−t) p(1−p) ∂²V/∂p² = 0
```

**Transforms** via θ = Θ(t) to the **constant-coefficient** standard Wright-Fisher PDE:

```
∂U/∂θ + ½ p(1−p) ∂²U/∂p² = 0
```

**All time dependence is absorbed into the time substitution.** Any solution method for the standard model works directly:
- Eigenfunction expansion
- Finite differences (with a fixed matrix at every step — can be pre-factored)
- The discretization is the same at every time step

### 5.3 Monte Carlo Simulation

Euler-Maruyama:

```
p_{i+1} = p_i + σ₀ h(T − t_i) √(p_i(1−p_i)) √(Δt) Z_i,    Z_i ~ N(0,1)
```

with clamping/absorption at boundaries.

**Better approach**: Simulate in Θ-time. Generate a standard Wright-Fisher path p̄(θ) on a uniform grid in θ ∈ [0, Θ(T)], then map to calendar time via t = Θ⁻¹(θ). Avoids non-uniform time stepping.

**Variance reduction**: Since p is a martingale, E[p(T)] = p(0) provides a natural control variate.

---

## 6. Why This Is the Most Promising Candidate

### 6.1 Separation of Concerns

Two independent empirical questions:

**(a) Does p(1−p) scaling fit?** Test whether:

```
realized_var(Δp) / (Δt · h²(T−t))  ∝  p(1−p)
```

If yes → Wright-Fisher base model confirmed.

**(b) What does h(τ) look like?** Estimate from:

```
h²(τ) ∝ realized_var(Δp) / (Δt · p(1−p))
```

aggregated across price levels at the same time-to-expiry.

Each component validated independently. If one fails, you know which to fix.

### 6.2 Everything Inherited

| Property | Standard WF | Time-Changed WF |
|----------|-------------|-----------------|
| Martingale | Yes | Yes |
| Bounded on [0,1] | Yes | Yes |
| Absorbing boundaries | Yes | Yes |
| Known transition density | Yes | Yes (via time substitution) |
| Eigenfunction expansion | Yes | Yes (same eigenfunctions) |
| Simple simulation | Yes | Yes |

### 6.3 Adds What Pure Wright-Fisher Lacks

Volatility collapse at expiry — empirically necessary for prediction markets where uncertainty resolves as the event approaches.

### 6.4 Analytical Tractability

The time substitution Θ(t) reduces **everything** to the standard Wright-Fisher. No new PDEs, no new analytical tools. Just evaluate known formulas at the effective time.

---

## 7. Comparison to Alternatives

| Property | TC-WF | Pure WF | Jacobi | Logit-Normal | Brownian Bridge |
|----------|-------|---------|--------|--------------|-----------------|
| Martingale | Yes | Yes | **No** | Approx | **No** |
| Bounded [0,1] | Yes | Yes | Yes | **No** (approx) | **No** |
| Vol collapse | Yes | **No** | **No** | Possible | Yes |
| Absorbing boundaries | Yes | Yes | No (reflecting) | **No** | N/A |
| Closed-form density | Yes | Yes | Yes | **No** | Yes |
| No-arbitrage | Yes | Yes | **No** | Approx | **No** |
| Flexible vol | Yes (h free) | No | No | Moderate | **No** |

### Key comparisons:

**vs. Jacobi**: Jacobi introduces drift (mean-reversion) that **violates the martingale/no-arbitrage property**. It's appropriate for interest rates, not for prediction market prices that should be fair forecasts.

**vs. Logit-Normal**: The Ito correction required for the martingale constraint is messy. When you enforce it, you recover `dp = σ_X p(1−p) dW` — essentially the same SDE as Wright-Fisher. The logit-normal is a computational lens, not a fundamentally different model.

**vs. Brownian Bridge**: Requires a known endpoint. Not bounded on [0,1]. Not a martingale. The TC-WF captures bridge-like behavior (volatility collapse) without these problems.

---

## 8. Key References

### Time Changes — Foundational
1. **Dambis (1965).** "On the decomposition of continuous submartingales."
2. **Dubins & Schwarz (1965).** "On continuous martingales." *PNAS*, 53(5), 913-916.
3. **Monroe (1978).** "Processes that can be embedded in Brownian motion." *Annals of Probability*, 6(1), 42-56.
4. **Revuz & Yor (1999).** *Continuous Martingales and Brownian Motion*, 3rd ed. Springer. Chapter V.
5. **Karatzas & Shreve (1991).** *Brownian Motion and Stochastic Calculus*, 2nd ed. Springer.

### Time Changes in Finance
6. **Clark (1973).** "A subordinated stochastic process model with finite variance for speculative prices." *Econometrica*, 41(1), 135-155.
7. **Carr & Wu (2004).** "Time-changed Levy processes and option pricing." *J. Financial Economics*, 71(1), 113-141.
8. **Carr, Geman, Madan & Yor (2003).** "Stochastic volatility for Levy processes." *Mathematical Finance*, 13(3), 345-382.
9. **Madan & Seneta (1990).** "The Variance Gamma model for share market returns." *J. Business*, 63(4), 511-524.

### Wright-Fisher Diffusion
10. **Karlin & Taylor (1981).** *A Second Course in Stochastic Processes*. Academic Press. Ch. 15.
11. **Ethier & Kurtz (1986).** *Markov Processes: Characterization and Convergence*. Wiley.
12. **Griffiths (1979).** "Exact sampling distributions from the infinite neutral alleles model." *Advances in Applied Probability*.

### Volatility Modeling
13. **Gatheral (2006).** *The Volatility Surface*. Wiley. Ch. 4 on time-dependent volatility.
14. **Dupire (1994).** "Pricing with a smile." *Risk*, 7(1), 18-20.

---

## Mathematical Summary

| Component | Formula |
|-----------|---------|
| **SDE** | `dp = σ₀ h(T−t) √(p(1−p)) dW` |
| **Effective time** | `Θ(t) = σ₀² ∫₀ᵗ h²(T−s) ds` |
| **Key identity** | `p(t) = p̄(Θ(t))` where p̄ is standard WF |
| **Transition density** | `q(s,x; t,y) = q̄(Θ(t) − Θ(s); x, y)` |
| **Pricing PDE** | `∂U/∂θ + ½ p(1−p) ∂²U/∂p² = 0` (constant coefficients!) |
| **Recommended h** | `h(τ) = (τ/T)^α` with α > 0 |
| **Parameters** | σ₀ (overall vol level), α (collapse rate) |
