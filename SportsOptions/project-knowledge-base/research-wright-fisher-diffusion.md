# The Wright-Fisher Diffusion Process: Research Summary

## 1. Mathematical Definition and SDE

The Wright-Fisher diffusion is defined by the stochastic differential equation:

```
dp(t) = σ √(p(t)(1 − p(t))) dW(t)
```

where:
- `p(t) ∈ [0, 1]` is the state variable (allele frequency in genetics, probability in our context)
- `σ > 0` is the volatility parameter
- `W(t)` is a standard Brownian motion

This is the **driftless** (neutral) form. The more general Wright-Fisher diffusion with drift (selection, mutation, or mean-reversion) takes the form:

```
dp(t) = μ(p) dt + σ √(p(t)(1 − p(t))) dW(t)
```

Common drift specifications include:

- **With selection (directional drift):** `μ(p) = s · p(1 − p)`, giving `dp = s · p(1−p) dt + σ√(p(1−p)) dW`
- **With mutation / mean-reversion:** `μ(p) = θ₁(1 − p) − θ₂p`, pulling the process toward an interior equilibrium. This is the **Wright-Fisher diffusion with parent-independent mutation**, and it corresponds to boundary behavior where 0 and 1 are entrance (rather than absorbing) boundaries when `θ₁, θ₂ > 0`.
- **With both:** `μ(p) = [θ₁(1−p) − θ₂p] + s·p(1−p)`

The diffusion coefficient `g(p) = σ²p(1−p)` vanishes at both boundaries, which is the defining characteristic: the noise "turns off" as the process approaches 0 or 1.

### Infinitesimal Generator

The infinitesimal generator of the neutral Wright-Fisher diffusion is:

```
L f(p) = (σ²/2) p(1−p) f''(p)
```

and for the general case with mutation parameters `θ₁, θ₂`:

```
L f(p) = (σ²/2) p(1−p) f''(p) + [θ₁(1−p) − θ₂p] f'(p)
```

---

## 2. Origin in Population Genetics

The Wright-Fisher diffusion arises as the **continuous-time, continuous-state diffusion limit** of the discrete Wright-Fisher model of genetic drift, independently developed by Sewall Wright (1931) and Ronald Fisher (1930).

### The Discrete Wright-Fisher Model

Consider a population of `2N` gene copies (diploid population of size `N`) at a single locus with two alleles, A and a. Let `X_n` be the number of copies of allele A in generation `n`. Under random mating with no selection, mutation, or migration:

```
X_{n+1} | X_n ~ Binomial(2N, X_n / 2N)
```

Each generation, the next gene pool is formed by sampling `2N` alleles independently with replacement from the current pool.

### The Diffusion Limit

Setting `p_n = X_n / (2N)` and taking `N → ∞` while rescaling time by `t = n/(2N)` (measuring time in units of `2N` generations), the process `p(t)` converges weakly to the solution of:

```
dp(t) = (1/√(2N)) √(p(1−p)) dW(t)
```

In the standard parameterization (after absorbing population size into the time scale or volatility), this becomes:

```
dp(t) = σ √(p(1−p)) dW(t)
```

where `σ² = 1/(2N)` in the original genetic interpretation.

### What It Models in Genetics

- **Genetic drift**: Random fluctuations in allele frequencies due to finite population size
- **Fixation and loss**: The eventual fixation of one allele (p → 1) or loss (p → 0) in a finite population
- **Neutral evolution**: The fate of selectively neutral mutations
- The parameter `θ = 4Nμ` (where μ is mutation rate) controls the balance between drift and mutation

Kimura (1955, 1964) was instrumental in developing the diffusion approximation and deriving its transition density using eigenfunction expansions.

---

## 3. Key Properties

### 3.1 Boundedness on [0, 1]

The process is naturally confined to `[0, 1]`. This follows from the Feller boundary classification. Since the diffusion coefficient `σ²p(1−p)` vanishes at both endpoints faster than the drift can push the process away, the boundaries are **attainable**.

More precisely, consider the **scale function** and **speed measure** for the neutral case. The scale function satisfies:

```
s'(p) = exp(−∫ [2μ(p) / (σ²p(1−p))] dp)
```

For the driftless case (`μ = 0`), the scale function is simply `s(p) = p` (the identity, up to affine transformation), meaning the process is already in natural scale — it is a **martingale**.

### 3.2 Boundary Classification (Feller)

For the **neutral (driftless)** Wright-Fisher diffusion:
- Both boundaries 0 and 1 are **exit boundaries** (attainable, absorbing). The process hits 0 or 1 in finite time almost surely and stays there.

For the Wright-Fisher diffusion **with mutation** `μ(p) = θ₁(1−p) − θ₂p`:
- If `θ₁ > 0` and `θ₂ > 0` (mutation in both directions): both boundaries are **entrance boundaries** (unattainable from the interior). The process never hits 0 or 1.
- If `θ₁ = 0, θ₂ > 0`: boundary at 0 is exit/absorbing; boundary at 1 is entrance.
- The critical threshold is related to the **Feller condition**: boundary `i` is entrance if the corresponding mutation parameter `θ_i ≥ σ²/2`.

Formally, applying the Feller test: for the boundary at 0, we examine:

```
∫₀^ε [s(x) − s(0)] m(dx)   and   ∫₀^ε [s(ε) − s(x)] m(dx)
```

where `m` is the speed measure. For the neutral case, both integrals are finite, confirming exit boundaries.

### 3.3 Martingale Property

The neutral Wright-Fisher diffusion is a **bounded martingale**:

```
E[p(t) | p(s)] = p(s)   for all t ≥ s
```

By the martingale convergence theorem, `p(t) → p(∞)` a.s., and since the only absorbing states are 0 and 1:

```
P(p(∞) = 1 | p(0) = p₀) = p₀
P(p(∞) = 0 | p(0) = p₀) = 1 − p₀
```

This is directly analogous to a prediction market probability: the current price equals the risk-neutral probability of the event occurring.

### 3.4 Moments

For the neutral case, since `p(t)` is a martingale:

**First moment:** `E[p(t)] = p₀`

**Second moment / Variance:** Applying Ito's lemma to `p²`:

```
d(p²) = σ²p(1−p) dt + 2σp√(p(1−p)) dW
```

Taking expectations:

```
E[p(t)²] = p₀² + σ² ∫₀ᵗ E[p(s)(1−p(s))] ds
         = p₀² + σ² ∫₀ᵗ [E[p(s)] − E[p(s)²]] ds
         = p₀² + σ² ∫₀ᵗ [p₀ − E[p(s)²]] ds
```

This gives the ODE: `d/dt E[p²] = σ²(p₀ − E[p²])`, with solution:

```
E[p(t)²] = p₀ − (p₀ − p₀²)e^{−σ²t} = p₀ − p₀(1−p₀)e^{−σ²t}
```

Therefore:

```
Var(p(t)) = E[p²] − (E[p])² = p₀(1−p₀)(1 − e^{−σ²t})
```

As `t → ∞`, `Var(p(t)) → p₀(1−p₀)`, which is the variance of a Bernoulli(p₀) random variable — consistent with absorption at 0 or 1.

---

## 4. Analytical Results

### 4.1 Transition Density

The transition density of the Wright-Fisher diffusion is one of the most studied objects in mathematical population genetics. For the neutral case on `(0,1)` with absorbing boundaries, the transition function has three components:

```
P(p(t) ∈ dy | p(0) = x) = a₀(t,x)δ₀(dy) + a₁(t,x)δ₁(dy) + f(t,x,y)dy
```

where:
- `a₀(t,x)` = probability of absorption at 0 by time t
- `a₁(t,x)` = probability of absorption at 1 by time t
- `f(t,x,y)` = density of the absolutely continuous part on `(0,1)`

**Eigenfunction expansion (Kimura 1955):**

The continuous part of the transition density is:

```
f(t, x, y) = Σ_{n=1}^∞ λₙ e^{−λₙ σ²t/2} Qₙ(x) Qₙ(y) w(y)
```

where:
- `λₙ = n(n+1)/2` are the eigenvalues
- `Qₙ` are related to **Gegenbauer (ultraspherical) polynomials** or equivalently **Jacobi polynomials** `P_n^{(α,β)}` with `α = β = 0` (i.e., Legendre polynomials, adjusted for the weight)
- `w(y) = 1` is the speed density for the neutral case

More explicitly, using the orthogonal polynomial expansion:

```
f(t, x, y) = Σ_{n=1}^∞ (2n+1) e^{−n(n+1)σ²t/2} Pₙ(2x−1) Pₙ(2y−1)
```

where `Pₙ` are **Legendre polynomials**.

**For the Wright-Fisher diffusion with mutation** (`α = 2θ₁/σ², β = 2θ₂/σ²`):

The stationary distribution (when it exists, i.e., `α, β > 0`) is:

```
π(p) = [Γ(α+β) / (Γ(α)Γ(β))] p^{α−1}(1−p)^{β−1}
```

This is the **Beta(α, β) distribution**. The transition density is:

```
f(t, x, y) = π(y) Σ_{n=0}^∞ e^{−λₙ t} Rₙ^{(α,β)}(x) Rₙ^{(α,β)}(y) / ||Rₙ||²
```

where `Rₙ^{(α,β)}` are **Jacobi polynomials** and:

```
λₙ = (σ²/2) n(n + α + β − 1)
```

### 4.2 Hitting Time Distributions

**Absorption time** (neutral case): Let `T = inf{t : p(t) ∈ {0, 1}}` be the time to absorption. Starting from `p(0) = x`:

```
E[T | p(0) = x] = −(2/σ²)[x log(x) + (1−x)log(1−x)]
```

This is maximized at `x = 1/2`, giving `E[T] = (2 log 2)/σ²`.

The full distribution of absorption time has the representation:

```
P(T > t | p(0) = x) = Σ_{n=1}^∞ cₙ(x) e^{−n(n+1)σ²t/2}
```

The dominant eigenvalue `λ₁ = σ²` gives the asymptotic decay rate: `P(T > t) ~ C(x) e^{−σ²t}` for large `t`.

### 4.3 Absorption Probabilities over Time

The probability of being absorbed at 1 by time `t`:

```
a₁(t, x) = x − ∫₀¹ y · f(t, x, y) dy
```

As `t → ∞`, `a₁ → x` (consistent with the martingale property: the probability of eventual fixation at 1 equals the starting value).

---

## 5. Connection to the Beta Distribution

### 5.1 Stationary Distribution

The Wright-Fisher diffusion with mutation parameters `θ₁, θ₂ > 0` has the Beta distribution as its unique stationary distribution:

```
p(∞) ~ Beta(α, β)   where  α = 2θ₁/σ²,  β = 2θ₂/σ²
```

### 5.2 The Beta Diffusion / Jacobi Diffusion

The Wright-Fisher diffusion with mutation is a special case of the **Jacobi diffusion** (also called the Beta diffusion), defined by:

```
dp = [a − (a+b)p] dt + σ√(p(1−p)) dW
```

where `a = θ₁` and `b = θ₂`. When `2a/σ² ≥ 1` and `2b/σ² ≥ 1`, the process stays strictly in `(0,1)` and has the `Beta(2a/σ², 2b/σ²)` stationary distribution.

### 5.3 Transition Density via Beta Mixtures

An alternative representation of the transition density expresses it as a **mixture of Beta densities**:

```
f(t, x, y) = Σ_{n=0}^∞ wₙ(t, x) · Beta(y; n + α, N−n + β)
```

where the weights `wₙ` involve Poisson-type terms (the Beta-with-immigration representation).

---

## 6. Use in Mathematical Finance

### 6.1 The Jacobi/Wright-Fisher Model in Finance

**Interest rate modeling:** Delbaen and Shirakawa (2002) studied the Jacobi diffusion as a model for interest rates bounded between a floor and ceiling:

```
dr(t) = κ(θ − r(t))dt + σ√(r(t)(r_max − r(t))) dW(t)
```

After rescaling to `[0, 1]`, this is exactly the Wright-Fisher diffusion with mean reversion.

**Stochastic correlation modeling:** The Jacobi diffusion has been used to model stochastic correlation between assets, since correlations are bounded in `[-1, 1]` (mapped to `[0,1]`). (Emmerich, 2007)

**The Jacobi Stochastic Volatility Model:** Ackerer, Filipovic, and Pulido (2018) developed a full stochastic volatility model where the variance process follows a Jacobi diffusion, obtaining **closed-form characteristic functions** via polynomial techniques.

### 6.2 Prediction Markets Specifically

The direct application of Wright-Fisher dynamics to prediction market pricing is relatively novel. The key structural insight:

- A prediction market contract pays 1 if event occurs, 0 otherwise
- The market price `p(t)` represents the consensus probability
- The price must converge to 0 or 1 at expiry (resolution)
- The neutral Wright-Fisher diffusion `dp = σ√(p(1−p))dW` naturally models this

This is structurally identical to the population genetics setting: "fixation" = event occurs, "loss" = event does not occur.

---

## 7. Strengths and Limitations for Prediction Market Modeling

### Strengths

1. **Natural boundedness**: The process stays in `[0, 1]` without artificial barriers — the volatility itself enforces the bounds.
2. **Absorbing boundaries**: 0 and 1 are absorbing in the neutral case, matching binary resolution.
3. **Martingale property**: Consistent with efficient market hypothesis — the price equals the expected value of the binary payoff.
4. **Volatility structure**: `σ√(p(1−p))` means volatility is highest near `p = 0.5` (maximum uncertainty) and lowest near 0 and 1.
5. **Analytical tractability**: Eigenfunction expansions, moment formulas, connections to classical orthogonal polynomials.
6. **Variance formula**: `Var(p(t)) = p₀(1−p₀)(1 − e^{−σ²t})` — clean and interpretable.

### Limitations

1. **Homogeneous volatility**: Constant `σ` doesn't capture time-dependent dynamics (vol collapse near expiry). Needs augmentation with `σ(t)`.
2. **No jumps**: Cannot capture discrete information shocks (injury reports, etc.). Needs jump-diffusion extension.
3. **Finite expiry vs. infinite horizon**: Classical model runs on `[0, ∞)`. For fixed expiry `T`, need time-dependent volatility or conditioning.
4. **The absorption problem**: The process may reach 0 or 1 before the actual event resolves — may be "too absorbing" for markets where prices hover near extremes.
5. **Slow eigenfunction convergence**: For small times `t`, the spectral expansion converges slowly.

---

## 8. Option Pricing Under Wright-Fisher Dynamics

### 8.1 European Options

European call with strike `K` and expiry `T_opt` on a probability process:

```
C(p₀, K, T) = E[max(p(T) − K, 0) | p(0) = p₀]
```

Decomposed using the transition function:

```
C = a₁(T, p₀)(1 − K) + ∫_K^1 (y − K) f(T, p₀, y) dy
```

where `a₁` is the absorption probability at 1 and `f` is the continuous transition density.

### 8.2 Computation Methods

**Spectral method**: Substitute the eigenfunction expansion and compute polynomial integrals.

**PDE method**: The option price `V(t, p)` satisfies:

```
∂V/∂t + (σ²/2) p(1−p) ∂²V/∂p² = 0
```

(zero rate in prediction market numeraire). Boundary conditions: `V(t, 0) = 0`, `V(t, 1) = 1 − K`, `V(T, p) = max(p − K, 0)`.

**Monte Carlo**: Euler-Maruyama scheme with truncation/reflection at boundaries. The Jenkins-Spano (2017) exact simulation algorithm avoids discretization bias entirely.

**Polynomial expansion (Ackerer-Filipovic)**: For the Jacobi diffusion, option prices admit expansions in Jacobi polynomials with coefficients satisfying linear ODEs. This is likely the most efficient analytical approach.

### 8.3 Put-Call Parity

Since `p(t)` is a martingale under zero rates:

```
C(p₀, K, T) − P(p₀, K, T) = p₀ − K
```

### 8.4 Asymptotic Check

As `T → ∞`, `p(T) → Bernoulli(p₀)`, so:

```
C(p₀, K, ∞) = p₀(1−K)  for K ∈ (0,1)
```

---

## 9. Key Papers and References

### Foundational Population Genetics
1. **Fisher, R.A. (1930).** *The Genetical Theory of Natural Selection.* Oxford University Press.
2. **Wright, S. (1931).** "Evolution in Mendelian populations." *Genetics*, 16(2), 97-159.
3. **Kimura, M. (1955).** "Solution of a process of random genetic drift with a continuous model." *PNAS*, 41(3), 144-150.
4. **Kimura, M. (1964).** "Diffusion models in population genetics." *Journal of Applied Probability*, 1(2), 177-232.
5. **Ewens, W.J. (2004).** *Mathematical Population Genetics I.* 2nd edition, Springer.
6. **Griffiths, R.C. (1979).** "A transition density expansion for a multi-allele diffusion model." *Advances in Applied Probability*, 11(2), 310-325.

### Diffusion Theory
7. **Feller, W. (1952).** "The parabolic differential equations and the associated semi-groups of transformations." *Annals of Mathematics*, 55(3), 468-519.
8. **Karlin, S. and Taylor, H.M. (1981).** *A Second Course in Stochastic Processes.* Academic Press.

### Mathematical Finance Applications
9. **Delbaen, F. and Shirakawa, H. (2002).** "An interest rate model with upper and lower bounds." *Asia-Pacific Financial Markets*, 9(3-4), 191-209.
10. **Ackerer, D., Filipovic, D., and Pulido, S. (2018).** "The Jacobi Stochastic Volatility Model." *Finance and Stochastics*, 22, 667-700.
11. **Filipovic, D. and Larsson, M. (2016).** "Polynomial diffusions and applications in finance." *Finance and Stochastics*, 20(4), 931-972.
12. **Ackerer, D. and Filipovic, D. (2020).** "Option Pricing with Orthogonal Polynomial Expansions." *Mathematical Finance*, 30(1), 47-84.

### Computational Methods
13. **Jenkins, P.A. and Spano, D. (2017).** "Exact simulation of the Wright-Fisher diffusion." *Annals of Applied Probability*, 27(3), 1478-1509.
