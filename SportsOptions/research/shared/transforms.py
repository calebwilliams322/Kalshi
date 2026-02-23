"""Mathematical transforms and utilities for probability path analysis."""

import numpy as np
import pandas as pd

# ---------------------------------------------------------------------------
# Probability / logit transforms
# ---------------------------------------------------------------------------

def clamp(p, lo=0.01, hi=0.99):
    """Clamp probabilities to [lo, hi] to avoid logit boundary blowup."""
    return np.clip(p, lo, hi)


def logit(p, lo=0.01, hi=0.99):
    """Logit transform: log(p / (1-p)), with clamping."""
    p_c = clamp(p, lo, hi)
    return np.log(p_c / (1.0 - p_c))


def inv_logit(x):
    """Inverse logit (sigmoid): 1 / (1 + exp(-x))."""
    return 1.0 / (1.0 + np.exp(-x))


def cents_to_prob(c):
    """Convert Kalshi price in cents (0-100) to probability (0-1)."""
    return np.asarray(c, dtype=float) / 100.0


# ---------------------------------------------------------------------------
# Volatility helpers
# ---------------------------------------------------------------------------

def realized_vol(series, window=20):
    """Rolling realized volatility (std of first differences).

    Parameters
    ----------
    series : array-like
        Price or logit series.
    window : int
        Rolling window size.

    Returns
    -------
    pd.Series
    """
    s = pd.Series(series)
    return s.diff().rolling(window).std()


def annualize_vol(vol, dt_minutes=5, trading_minutes_per_year=252 * 6.5 * 60):
    """Scale a per-step volatility to annualized units.

    Parameters
    ----------
    vol : float or array-like
        Volatility measured at the given dt_minutes frequency.
    dt_minutes : float
        Minutes per observation step.
    trading_minutes_per_year : float
        Total trading minutes in a year (default: equity convention).

    Returns
    -------
    float or array-like
    """
    steps_per_year = trading_minutes_per_year / dt_minutes
    return vol * np.sqrt(steps_per_year)
