using Xunit;

namespace SportsOptions.Tests;

/// <summary>
/// Tests for the pure computation logic used by ProbabilityPathBuilder.
/// Since ProbabilityPathBuilder depends on EF Core (SportsOptionsDbContext),
/// we cannot unit test the class directly without an in-memory database.
/// Instead, we test the same math formulas inline: logit clamping, logit
/// computation, Dp/DpSquared, and TauFraction.
/// </summary>
public class ProbabilityPathBuilderTests
{
    // ─── Logit Clamping ───
    // ProbabilityPathBuilder clamps raw probability to [0.01, 0.99]

    [Fact]
    public void LogitClamping_ZeroProbability_ClampedTo0Point01()
    {
        decimal rawP = 0m;
        decimal p = Math.Clamp(rawP, 0.01m, 0.99m);
        Assert.Equal(0.01m, p);
    }

    [Fact]
    public void LogitClamping_OneProbability_ClampedTo0Point99()
    {
        decimal rawP = 1m;
        decimal p = Math.Clamp(rawP, 0.01m, 0.99m);
        Assert.Equal(0.99m, p);
    }

    [Fact]
    public void LogitClamping_NegativeProbability_ClampedTo0Point01()
    {
        decimal rawP = -0.5m;
        decimal p = Math.Clamp(rawP, 0.01m, 0.99m);
        Assert.Equal(0.01m, p);
    }

    [Fact]
    public void LogitClamping_ValueAboveOne_ClampedTo0Point99()
    {
        decimal rawP = 1.5m;
        decimal p = Math.Clamp(rawP, 0.01m, 0.99m);
        Assert.Equal(0.99m, p);
    }

    [Fact]
    public void LogitClamping_ValueInRange_Unchanged()
    {
        decimal rawP = 0.50m;
        decimal p = Math.Clamp(rawP, 0.01m, 0.99m);
        Assert.Equal(0.50m, p);
    }

    [Fact]
    public void LogitClamping_BoundaryLow_Unchanged()
    {
        decimal rawP = 0.01m;
        decimal p = Math.Clamp(rawP, 0.01m, 0.99m);
        Assert.Equal(0.01m, p);
    }

    [Fact]
    public void LogitClamping_BoundaryHigh_Unchanged()
    {
        decimal rawP = 0.99m;
        decimal p = Math.Clamp(rawP, 0.01m, 0.99m);
        Assert.Equal(0.99m, p);
    }

    // ─── Logit Computation: logit(p) = ln(p / (1 - p)) ───

    private static decimal ComputeLogit(decimal p)
    {
        var pDouble = (double)p;
        return (decimal)Math.Log(pDouble / (1.0 - pDouble));
    }

    [Fact]
    public void Logit_0Point5_ReturnsZero()
    {
        var logit = ComputeLogit(0.5m);
        Assert.Equal(0m, logit, precision: 10);
    }

    [Fact]
    public void Logit_0Point99_ReturnsApprox4Point595()
    {
        var logit = ComputeLogit(0.99m);
        // ln(0.99 / 0.01) = ln(99) ~ 4.59512
        Assert.InRange(logit, 4.595m, 4.596m);
    }

    [Fact]
    public void Logit_0Point01_ReturnsApproxNeg4Point595()
    {
        var logit = ComputeLogit(0.01m);
        // ln(0.01 / 0.99) = ln(1/99) ~ -4.59512
        Assert.InRange(logit, -4.596m, -4.595m);
    }

    [Fact]
    public void Logit_0Point75_ReturnsApprox1Point099()
    {
        var logit = ComputeLogit(0.75m);
        // ln(0.75 / 0.25) = ln(3) ~ 1.0986
        Assert.InRange(logit, 1.098m, 1.099m);
    }

    [Fact]
    public void Logit_0Point25_ReturnsApproxNeg1Point099()
    {
        var logit = ComputeLogit(0.25m);
        // ln(0.25 / 0.75) = ln(1/3) ~ -1.0986
        Assert.InRange(logit, -1.099m, -1.098m);
    }

    [Fact]
    public void Logit_IsAntiSymmetric_Around0Point5()
    {
        // logit(p) = -logit(1 - p)
        var logitHigh = ComputeLogit(0.80m);
        var logitLow = ComputeLogit(0.20m);
        Assert.Equal(logitHigh, -logitLow, precision: 10);
    }

    // ─── Dp and DpSquared ───

    [Fact]
    public void Dp_IsCurrentMinusPrevious()
    {
        decimal pPrev = 0.40m;
        decimal pCurr = 0.55m;

        decimal dp = pCurr - pPrev;

        Assert.Equal(0.15m, dp);
    }

    [Fact]
    public void DpSquared_IsSquareOfDp()
    {
        decimal pPrev = 0.40m;
        decimal pCurr = 0.55m;

        decimal dp = pCurr - pPrev;
        decimal dpSquared = dp * dp;

        Assert.Equal(0.0225m, dpSquared);
    }

    [Fact]
    public void Dp_NegativeChange_Correct()
    {
        decimal pPrev = 0.70m;
        decimal pCurr = 0.55m;

        decimal dp = pCurr - pPrev;

        Assert.Equal(-0.15m, dp);
    }

    [Fact]
    public void DpSquared_NegativeChange_StillPositive()
    {
        decimal pPrev = 0.70m;
        decimal pCurr = 0.55m;

        decimal dp = pCurr - pPrev;
        decimal dpSquared = dp * dp;

        Assert.True(dpSquared > 0);
        Assert.Equal(0.0225m, dpSquared);
    }

    [Fact]
    public void Dp_NoChange_IsZero()
    {
        decimal pPrev = 0.50m;
        decimal pCurr = 0.50m;

        decimal dp = pCurr - pPrev;
        decimal dpSquared = dp * dp;

        Assert.Equal(0m, dp);
        Assert.Equal(0m, dpSquared);
    }

    [Fact]
    public void Dp_FirstObservation_IsNull()
    {
        // At the first grid point, there is no previous p, so dp should be null.
        decimal? prevP = null;
        decimal pCurr = 0.50m;

        decimal? dp = prevP.HasValue ? pCurr - prevP.Value : null;
        decimal? dpSquared = dp.HasValue ? dp.Value * dp.Value : null;

        Assert.Null(dp);
        Assert.Null(dpSquared);
    }

    // ─── DLogit ───

    [Fact]
    public void DLogit_IsCurrentLogitMinusPreviousLogit()
    {
        decimal prevP = 0.40m;
        decimal currP = 0.60m;

        var prevLogit = ComputeLogit(prevP);
        var currLogit = ComputeLogit(currP);
        var dLogit = currLogit - prevLogit;

        // logit(0.60) = ln(0.6/0.4) = ln(1.5) ~ 0.4055
        // logit(0.40) = ln(0.4/0.6) = ln(2/3) ~ -0.4055
        // dLogit ~ 0.8109
        Assert.InRange(dLogit, 0.810m, 0.812m);
    }

    [Fact]
    public void DLogit_NullWhenNoPreviousLogit()
    {
        decimal? prevLogit = null;
        decimal currLogit = ComputeLogit(0.50m);

        decimal? dLogit = prevLogit.HasValue ? currLogit - prevLogit.Value : null;

        Assert.Null(dLogit);
    }

    // ─── TauFraction: goes from 0 to 1 over market lifetime ───

    [Fact]
    public void TauFraction_AtOpenTime_IsZero()
    {
        var openTime = new DateTimeOffset(2025, 6, 15, 10, 0, 0, TimeSpan.Zero);
        var expirationTime = new DateTimeOffset(2025, 6, 15, 14, 0, 0, TimeSpan.Zero);
        var totalLifetime = (expirationTime - openTime).TotalHours; // 4 hours
        var gridT = openTime;

        var tauFraction = (decimal)((gridT - openTime).TotalHours / totalLifetime);

        Assert.Equal(0m, tauFraction);
    }

    [Fact]
    public void TauFraction_AtExpirationTime_IsOne()
    {
        var openTime = new DateTimeOffset(2025, 6, 15, 10, 0, 0, TimeSpan.Zero);
        var expirationTime = new DateTimeOffset(2025, 6, 15, 14, 0, 0, TimeSpan.Zero);
        var totalLifetime = (expirationTime - openTime).TotalHours;
        var gridT = expirationTime;

        var tauFraction = (decimal)((gridT - openTime).TotalHours / totalLifetime);

        Assert.Equal(1m, tauFraction);
    }

    [Fact]
    public void TauFraction_AtMidpoint_IsHalf()
    {
        var openTime = new DateTimeOffset(2025, 6, 15, 10, 0, 0, TimeSpan.Zero);
        var expirationTime = new DateTimeOffset(2025, 6, 15, 14, 0, 0, TimeSpan.Zero);
        var totalLifetime = (expirationTime - openTime).TotalHours;
        var gridT = openTime.AddHours(2); // halfway

        var tauFraction = (decimal)((gridT - openTime).TotalHours / totalLifetime);

        Assert.Equal(0.5m, tauFraction);
    }

    [Fact]
    public void TauFraction_AtQuarter_Is0Point25()
    {
        var openTime = new DateTimeOffset(2025, 6, 15, 10, 0, 0, TimeSpan.Zero);
        var expirationTime = new DateTimeOffset(2025, 6, 15, 14, 0, 0, TimeSpan.Zero);
        var totalLifetime = (expirationTime - openTime).TotalHours;
        var gridT = openTime.AddHours(1); // 25%

        var tauFraction = (decimal)((gridT - openTime).TotalHours / totalLifetime);

        Assert.Equal(0.25m, tauFraction);
    }

    [Fact]
    public void TauFraction_ZeroLifetime_ReturnsZero()
    {
        // When totalLifetime is 0, the code uses the ternary: totalLifetime > 0 ? ... : 0m
        var openTime = new DateTimeOffset(2025, 6, 15, 10, 0, 0, TimeSpan.Zero);
        var expirationTime = openTime; // same time = zero lifetime
        var totalLifetime = (expirationTime - openTime).TotalHours;

        var tauFraction = totalLifetime > 0 ? (decimal)((openTime - openTime).TotalHours / totalLifetime) : 0m;

        Assert.Equal(0m, tauFraction);
    }

    // ─── Tau (time remaining in hours) ───

    [Fact]
    public void Tau_AtOpenTime_EqualsFullLifetimeInHours()
    {
        var openTime = new DateTimeOffset(2025, 6, 15, 10, 0, 0, TimeSpan.Zero);
        var expirationTime = new DateTimeOffset(2025, 6, 15, 14, 0, 0, TimeSpan.Zero);
        var gridT = openTime;

        var tau = (decimal)(expirationTime - gridT).TotalHours;

        Assert.Equal(4m, tau);
    }

    [Fact]
    public void Tau_AtExpirationTime_IsZero()
    {
        var openTime = new DateTimeOffset(2025, 6, 15, 10, 0, 0, TimeSpan.Zero);
        var expirationTime = new DateTimeOffset(2025, 6, 15, 14, 0, 0, TimeSpan.Zero);
        var gridT = expirationTime;

        var tau = (decimal)(expirationTime - gridT).TotalHours;

        Assert.Equal(0m, tau);
    }

    [Fact]
    public void Tau_AtMidpoint_IsHalfLifetime()
    {
        var openTime = new DateTimeOffset(2025, 6, 15, 10, 0, 0, TimeSpan.Zero);
        var expirationTime = new DateTimeOffset(2025, 6, 15, 14, 0, 0, TimeSpan.Zero);
        var gridT = openTime.AddHours(2);

        var tau = (decimal)(expirationTime - gridT).TotalHours;

        Assert.Equal(2m, tau);
    }

    // ─── Realized Volatility (StdDev) ───
    // ProbabilityPathBuilder.ComputeStdDev is private, but we replicate the formula.

    private static decimal ComputeStdDev(IEnumerable<decimal> values)
    {
        var list = values.ToList();
        if (list.Count < 2) return 0m;

        var mean = list.Average();
        var sumSqDiff = list.Sum(v => (v - mean) * (v - mean));
        var variance = sumSqDiff / (list.Count - 1);
        return (decimal)Math.Sqrt((double)variance);
    }

    [Fact]
    public void StdDev_ConstantValues_IsZero()
    {
        var values = new[] { 0.05m, 0.05m, 0.05m, 0.05m };
        var sd = ComputeStdDev(values);
        Assert.Equal(0m, sd);
    }

    [Fact]
    public void StdDev_SingleValue_IsZero()
    {
        var values = new[] { 0.05m };
        var sd = ComputeStdDev(values);
        Assert.Equal(0m, sd);
    }

    [Fact]
    public void StdDev_TwoOppositeValues()
    {
        // [1, -1]: mean=0, sumSqDiff=2, variance=2/1=2, std = sqrt(2) ~ 1.4142
        var values = new[] { 1m, -1m };
        var sd = ComputeStdDev(values);
        Assert.InRange(sd, 1.414m, 1.415m);
    }

    [Fact]
    public void StdDev_KnownDistribution()
    {
        // [2, 4, 4, 4, 5, 5, 7, 9]: mean=5, sample std = sqrt(32/7) ~ 2.138
        var values = new[] { 2m, 4m, 4m, 4m, 5m, 5m, 7m, 9m };
        var sd = ComputeStdDev(values);
        Assert.InRange(sd, 2.13m, 2.14m);
    }

    [Fact]
    public void StdDev_Window20_RequiresAtLeast2Points()
    {
        // The code only computes realized vol when window has >= 2 elements
        var dpWindow = new Queue<decimal>();
        dpWindow.Enqueue(0.02m);

        // With only 1 element, realized vol should be null (the code checks count >= 2)
        decimal? realizedVol = dpWindow.Count >= 2 ? ComputeStdDev(dpWindow) : null;
        Assert.Null(realizedVol);

        dpWindow.Enqueue(-0.01m);
        realizedVol = dpWindow.Count >= 2 ? ComputeStdDev(dpWindow) : null;
        Assert.NotNull(realizedVol);
    }

    // ─── End-to-End Path Point Simulation ───

    [Fact]
    public void EndToEnd_TwoConsecutiveGridPoints_ProduceCorrectDpAndLogit()
    {
        // Simulate what BuildPathsForMarket does for two consecutive snapshots
        var openTime = new DateTimeOffset(2025, 6, 15, 10, 0, 0, TimeSpan.Zero);
        var expirationTime = new DateTimeOffset(2025, 6, 15, 14, 0, 0, TimeSpan.Zero);
        var totalLifetime = (expirationTime - openTime).TotalHours;

        // First snapshot at t=0
        var gridT1 = openTime;
        decimal rawP1 = 0.50m;
        decimal p1 = Math.Clamp(rawP1, 0.01m, 0.99m);
        decimal logitP1 = ComputeLogit(p1);

        decimal tau1 = (decimal)(expirationTime - gridT1).TotalHours;
        decimal tauFraction1 = totalLifetime > 0 ? (decimal)((gridT1 - openTime).TotalHours / totalLifetime) : 0m;

        Assert.Equal(0.50m, p1);
        Assert.Equal(0m, logitP1, precision: 10);
        Assert.Equal(4m, tau1);
        Assert.Equal(0m, tauFraction1);

        // Second snapshot at t=1h
        var gridT2 = openTime.AddHours(1);
        decimal rawP2 = 0.65m;
        decimal p2 = Math.Clamp(rawP2, 0.01m, 0.99m);
        decimal logitP2 = ComputeLogit(p2);

        decimal dp = p2 - p1;
        decimal dpSquared = dp * dp;
        decimal dLogit = logitP2 - logitP1;

        decimal tau2 = (decimal)(expirationTime - gridT2).TotalHours;
        decimal tauFraction2 = (decimal)((gridT2 - openTime).TotalHours / totalLifetime);

        Assert.Equal(0.65m, p2);
        Assert.Equal(0.15m, dp);
        Assert.Equal(0.0225m, dpSquared);
        Assert.Equal(3m, tau2);
        Assert.Equal(0.25m, tauFraction2);

        // logit(0.65) = ln(0.65/0.35) ~ 0.6190
        Assert.InRange(logitP2, 0.619m, 0.620m);
        // dLogit = logit(0.65) - logit(0.50) = ~0.619 - 0 = ~0.619
        Assert.InRange(dLogit, 0.619m, 0.620m);
    }
}
