# The Jacobi Diffusion Process: Research Summary

## 1. Mathematical Definition and SDE

The **Jacobi diffusion process** is a continuous-time stochastic process taking values in `[0, 1]`, governed by:

```
dp(t) = κ(θ − p(t)) dt + σ√(p(t)(1 − p(t))) dW(t)
```

where:
- `p(t) ∈ [0,1]` is the state variable (prediction market probability in our context)
- `κ > 0` is the **mean-reversion speed**
- `θ ∈ (0,1)` is the **long-run mean**
- `σ > 0` is the **volatility parameter**
- `W(t)` is a standard Brownian motion

The key structural feature is that the diffusion coefficient `σ√(p(1−p))` vanishes at both boundaries `p = 0` and `p = 1`, keeping the process confined to `[0,1]`.

### Infinitesimal Generator

```
Lf(p) = κ(θ − p)f'(p) + (σ²/2)p(1−p)f''(p)
```

---

## 2. Origin and History

### 2.1 Population Genetics: Wright-Fisher (1930s)

The earliest appearance of diffusions with the `√(p(1−p))` volatility structure is in population genetics. The Wright-Fisher model's diffusion limit with mutation pressure yields exactly the Jacobi diffusion structure: drift `μ(p) = v(1−p) − up = v − (u+v)p`, which is linear mean-reversion.

### 2.2 The Name "Jacobi Diffusion"

The name comes from the connection to **Jacobi polynomials**, which are the eigenfunctions of the generator. This connection was recognized through work by Karlin and McGregor (1964) on diffusion processes associated with classical orthogonal polynomial systems.

### 2.3 Mathematical Finance (1990s-2000s)

- **Delbaen and Shirakawa (2002)** studied existence/uniqueness and boundary behavior in a finance context
- **Gourieroux and Jasiak (2006)** provided comprehensive econometric treatment
- Used for modeling recovery rates, loss-given-default, and other bounded quantities

---

## 3. Key Properties

### 3.1 Mean-Reversion

The drift `κ(θ − p(t))` is an Ornstein-Uhlenbeck type mean-reversion. The conditional expectation:

```
E[p(t) | p(0)] = θ + (p(0) − θ)e^{−κt}
```

### 3.2 Stationary Distribution

The Jacobi diffusion admits a **Beta distribution** as its unique stationary distribution:

```
p(∞) ~ Beta(α, β)
```

where:

```
α = 2κθ/σ²,    β = 2κ(1−θ)/σ²
```

The stationary density:

```
π(p) = p^{α−1}(1−p)^{β−1} / B(α, β)
```

The stationary mean is `E[p(∞)] = θ` and stationary variance:

```
Var(p(∞)) = θ(1−θ) / (1 + 2κ/σ²)
```

### 3.3 Shape of Stationary Distribution

| Condition | Shape | Interpretation |
|-----------|-------|----------------|
| `α > 1, β > 1` | Unimodal, interior mode | Process concentrates around θ |
| `α = β = 1` | Uniform on [0,1] | Flat stationary distribution |
| `α < 1, β < 1` | U-shaped, bimodal at boundaries | Process spends time near 0 and 1 |
| `α < 1, β > 1` | J-shaped, mode at 0 | Process concentrates near 0 |
| `α > 1, β < 1` | Reverse J-shaped, mode at 1 | Process concentrates near 1 |

For prediction markets near expiry, the U-shaped case (`α, β < 1`) reflects probabilities converging toward 0 or 1.

---

## 4. Relationship to the Wright-Fisher Diffusion

### 4.1 Wright-Fisher as the Driftless Case

The neutral Wright-Fisher diffusion is the special case with `κ = 0`:

```
dp(t) = σ√(p(t)(1−p(t))) dW(t)
```

Therefore: **Jacobi = Wright-Fisher + linear mean-reverting drift**

### 4.2 Wright-Fisher with Mutation

The full Wright-Fisher diffusion with mutation is exactly the Jacobi diffusion with:

```
κ = (u+v)/(2Nₑ),    θ = v/(u+v),    σ = 1/√(2Nₑ)
```

### 4.3 Boundary Behavior Comparison

- **Neutral Wright-Fisher** (`κ = 0`): Both 0 and 1 are **absorbing** (exit boundaries). Corresponds to `α = β = 0`.
- **Jacobi with sufficient mean-reversion**: Both 0 and 1 are **entrance** boundaries (inaccessible). Requires Feller conditions `α ≥ 1` and `β ≥ 1`.

---

## 5. Transition Densities and Eigenfunction Expansions

### 5.1 Eigenfunction Expansion

The generator is self-adjoint with respect to the Beta stationary density. Its eigenfunctions are **Jacobi polynomials** `P_n^{(α−1, β−1)}(1 − 2p)`, with eigenvalues:

```
λₙ = −(σ²/2) n(n + α + β − 1),    n = 0, 1, 2, ...
```

Note `λ₀ = 0` (stationary distribution) and `λₙ < 0` for `n ≥ 1`.

The **transition density**:

```
q(t; p₀, p) = π(p) Σ_{n=0}^∞ (e^{λₙt} / hₙ) P_n^{(α−1,β−1)}(1−2p₀) P_n^{(α−1,β−1)}(1−2p)
```

where `hₙ` is the squared norm:

```
hₙ = Γ(n+α)Γ(n+β) / [n! (2n+α+β−1) Γ(n+α+β−1)]
```

### 5.2 Rate of Convergence to Stationarity

The spectral gap is `|λ₁| = κ`, meaning convergence to stationarity occurs at rate `e^{−κt}`, consistent with the mean-reversion speed.

### 5.3 Moment Formulas

All polynomial moments are available in closed form as sums of exponentials:

**First moment:**
```
E[p(t) | p₀] = θ + (p₀ − θ)e^{−κt}
```

**Variance** (using `a = e^{−κt}`, `b = e^{−(2κ+σ²)t}`):

The second moment involves combinations of `a` and `b` terms with coefficients depending on `p₀, θ, κ, σ`. The key property: **all polynomial moments E[p(t)^k | p₀] are polynomials in p₀**, making the Jacobi diffusion a **polynomial diffusion** — highly tractable analytically.

---

## 6. Applications in Finance

### 6.1 Interest Rate Modeling

Delbaen and Shirakawa (2002) proposed the Jacobi diffusion for bounded interest rates:

```
dr(t) = κ(θ − r(t))dt + σ√(r(t)(r_max − r(t))) dW(t)
```

After rescaling to `[0, 1]`, this is exactly the Jacobi diffusion.

### 6.2 The Jacobi Stochastic Volatility Model

Ackerer, Filipovic, and Pulido (2018) introduced a model where the variance process follows a Jacobi diffusion bounded on `[v_min, v_max]`:

```
dS(t)/S(t) = √(v(t)) dW^S(t)
dv(t) = κ(θ − v(t))dt + σ√((v(t) − v_min)(v_max − v(t))) dW^v(t)
```

This admits **polynomial expansions** for the characteristic function, enabling efficient option pricing via Fourier inversion. The bounded variance is more realistic than the CIR process in the Heston model.

### 6.3 Relationship to CIR/Heston

The CIR process `dv = κ(θ−v)dt + σ√(v) dW` is bounded below by 0 but unbounded above — a "one-sided" version of the Jacobi diffusion. Near `p = 0`, the Jacobi diffusion behaves locally like CIR since `√(p(1−p)) ≈ √(p)`.

### 6.4 Credit Risk and Correlation Modeling

- **Recovery rates / LGD**: Naturally bounded between 0 and 1, Beta stationary distribution matches empirical observations
- **Stochastic correlation**: Jacobi diffusions on `[-1, 1]` model time-varying correlations (Teng, Ehrhardt, Gunther 2016)

---

## 7. Boundary Behavior: Feller Conditions

### 7.1 Scale Function and Speed Measure

**Scale function derivative:**
```
s'(p) ∝ p^{−α}(1−p)^{−β}
```

**Speed measure density:**
```
m(p) ∝ p^{α−1}(1−p)^{β−1}
```

This is the Beta(α, β) density, confirming the stationary distribution.

### 7.2 Boundary Classification

| Condition on α | Boundary Type at p=0 |
|---|---|
| `α ≥ 1` | **Entrance** (inaccessible from interior) |
| `0 < α < 1` | **Regular** (accessible; reflecting or absorbing) |
| `α = 0` | **Exit** (absorbing; process reaches 0 and stays) |

Analogous classification at `p = 1` with `β` replacing `α`.

### 7.3 Summary

| Regime | Condition | Behavior |
|--------|-----------|----------|
| **Entrance** (0 and 1 inaccessible) | `α ≥ 1` and `β ≥ 1`, i.e., `2κθ ≥ σ²` and `2κ(1−θ) ≥ σ²` | Process stays in (0,1) forever |
| **Regular boundary at 0** | `0 < α < 1`, i.e., `2κθ < σ²` | Process can reach 0 |
| **Absorbing at 0 and 1** | `κ = 0` (neutral Wright-Fisher) | Process eventually hits 0 or 1 |

### 7.4 Implications for Prediction Markets

- **Before expiry:** Entrance boundaries (`α ≥ 1, β ≥ 1`) keep prices in (0,1). Requires `κ ≥ σ²/(2 min(θ, 1−θ))`.
- **At expiry:** Need absorbing boundaries for convergence to {0, 1}. Solution: make `κ` and/or `σ` **time-dependent**, relaxing the Feller condition as `t → T`.

---

## 8. Strengths and Limitations for Prediction Market Modeling

### Strengths

1. **Natural boundedness on [0,1]** without truncation or transformation
2. **Mean-reversion** captures empirical behavior of prediction market prices
3. **Analytical tractability**: Closed-form moments, transition density via Jacobi polynomials, eigenvalues
4. **Flexible distributional shape**: Beta stationary distribution covers unimodal, U-shaped, J-shaped
5. **Polynomial diffusion**: All moments are polynomials in the initial condition
6. **Option pricing via spectral expansion**: Expand payoff in Jacobi polynomial basis, price term-by-term

### Limitations

1. **Constant parameters don't capture expiry dynamics**: Time-homogeneous with entrance boundaries never reaches 0 or 1. Need time-dependent parameters.
2. **Linear drift may be too restrictive**: Asymmetric dynamics near extremes may not be captured
3. **No jumps**: Cannot model discrete information shocks
4. **Single-factor model**: May need multi-factor extensions
5. **Rigid volatility structure**: `√(p(1−p))` may not match all empirical patterns
6. **Only 3 parameters** (`κ, θ, σ`): May be too parsimonious. Time-dependent extensions help.

### Comparison with Alternatives

| Model | Boundedness | Tractability | Expiry Behavior |
|-------|-------------|--------------|-----------------|
| **Jacobi diffusion** | Natural [0,1] | High (spectral) | Requires time-dependent params |
| **Logit-normal** | Via transformation | Moderate | Can diverge in logit space → 0/1 |
| **Wright-Fisher (no drift)** | [0,1], absorbing | High | Naturally converges to 0 or 1 |
| **Bounded GBM (reflection)** | Ad hoc | Low | Requires stopping rule |
| **Brownian bridge to 0/1** | Not naturally bounded | Moderate | By construction |

---

## 9. Option Pricing with the Jacobi Diffusion

For European-style options on prediction market probabilities, expand the payoff in the Jacobi polynomial basis:

```
C₀ = e^{−rT} Σ_{n=0}^∞ e^{λₙT} cₙ · P_n^{(α−1,β−1)}(1 − 2p₀)
```

where:

```
cₙ = (1/hₙ) ∫₀¹ max(p−K, 0) P_n^{(α−1,β−1)}(1−2p) π(p) dp
```

The payoff expansion coefficients `cₙ` can be computed numerically or via recurrence relations for Jacobi polynomials. The series converges rapidly due to eigenvalue decay.

---

## 10. Key Papers and References

### Foundational / Mathematical
1. **Karlin, S. and McGregor, J. (1964).** "On some stochastic models in genetics." *Stochastic Models in Medicine and Biology.*
2. **Ethier, S.N. and Kurtz, T.G. (1986).** *Markov Processes: Characterization and Convergence.* Wiley.
3. **Forman, J.L. and Sorensen, M. (2008).** "The Pearson diffusions: A class of statistically tractable diffusion processes." *Scandinavian Journal of Statistics*, 35(3), 438-465.

### Finance Applications
4. **Delbaen, F. and Shirakawa, H. (2002).** "An interest rate model with upper and lower bounds." *Asia-Pacific Financial Markets*, 9, 191-209.
5. **Gourieroux, C. and Jasiak, J. (2006).** "Multivariate Jacobi process with application to smooth transitions." *Journal of Econometrics*, 131(1-2), 475-505.
6. **Ackerer, D., Filipovic, D., and Pulido, S. (2018).** "The Jacobi stochastic volatility model." *Finance and Stochastics*, 22(3), 667-700.
7. **Filipovic, D., Larsson, M., and Pulido, S. (2017).** "Polynomial processes with applications to finance." *Handbook of Numerical Analysis.*
8. **Linetsky, V. (2004).** "The spectral decomposition of the option value." *Int. J. Theoretical and Applied Finance*, 7(3), 337-384.

### Population Genetics
9. **Wright, S. (1931).** "Evolution in Mendelian populations." *Genetics*, 16, 97-159.
10. **Griffiths, R.C. and Spano, D. (2013).** "Diffusion processes and coalescent trees." *Probability and Mathematical Genetics.*

### Related Models
11. **Cox, J.C., Ingersoll, J.E., and Ross, S.A. (1985).** "A theory of the term structure of interest rates." *Econometrica*, 53(2), 385-407.
12. **Teng, L., Ehrhardt, M., and Gunther, M. (2016).** "On the Heston model with stochastic correlation." *Int. J. Theoretical and Applied Finance.*
13. **Szego, G. (1939).** *Orthogonal Polynomials.* AMS.

---

## Summary Table of Key Formulas

| Quantity | Formula |
|----------|---------|
| **SDE** | `dp = κ(θ−p)dt + σ√(p(1−p))dW` |
| **Stationary distribution** | `Beta(α, β)` with `α = 2κθ/σ²`, `β = 2κ(1−θ)/σ²` |
| **Conditional mean** | `E[p(t)|p₀] = θ + (p₀ − θ)e^{−κt}` |
| **Eigenvalues** | `λₙ = −(σ²/2)n(n + α + β − 1)` |
| **Eigenfunctions** | `P_n^{(α−1,β−1)}(1−2p)` (Jacobi polynomials) |
| **Spectral gap** | `|λ₁| = κ` |
| **Feller condition (entrance at 0)** | `α = 2κθ/σ² ≥ 1` |
| **Feller condition (entrance at 1)** | `β = 2κ(1−θ)/σ² ≥ 1` |
| **Scale function derivative** | `s'(p) ∝ p^{−α}(1−p)^{−β}` |
| **Speed measure density** | `m(p) ∝ p^{α−1}(1−p)^{β−1}` |
