"""Shared plotting defaults and helper functions."""

import numpy as np
import pandas as pd
import matplotlib.pyplot as plt
import seaborn as sns
from scipy import stats

from shared.transforms import logit

# ---------------------------------------------------------------------------
# Style
# ---------------------------------------------------------------------------

def set_style():
    """Apply consistent seaborn/matplotlib defaults for all notebooks."""
    sns.set_theme(style="whitegrid", context="notebook", font_scale=1.1)
    plt.rcParams.update({
        "figure.figsize": (12, 6),
        "figure.dpi": 100,
        "axes.titlesize": 14,
        "axes.labelsize": 12,
        "lines.linewidth": 1.5,
        "savefig.bbox": "tight",
    })


# ---------------------------------------------------------------------------
# Path plots
# ---------------------------------------------------------------------------

def plot_path(df, title="Probability Path", time_col="t", p_col="p", ax=None):
    """Plot a probability path with logit overlay on a twin axis.

    Parameters
    ----------
    df : pd.DataFrame
        Must contain time and probability columns.
    title : str
    time_col : str
    p_col : str
    ax : matplotlib.axes.Axes, optional

    Returns
    -------
    fig, (ax1, ax2)
    """
    if ax is None:
        fig, ax1 = plt.subplots(figsize=(12, 5))
    else:
        fig = ax.figure
        ax1 = ax

    ax1.plot(df[time_col], df[p_col], color="steelblue", label="p")
    ax1.set_ylabel("Probability (p)", color="steelblue")
    ax1.set_ylim(-0.05, 1.05)
    ax1.set_title(title)
    ax1.set_xlabel("Time")

    ax2 = ax1.twinx()
    logit_vals = logit(df[p_col].values)
    ax2.plot(df[time_col], logit_vals, color="coral", alpha=0.7, label="logit(p)")
    ax2.set_ylabel("logit(p)", color="coral")

    ax1.legend(loc="upper left")
    ax2.legend(loc="upper right")
    plt.tight_layout()
    return fig, (ax1, ax2)


# ---------------------------------------------------------------------------
# Distribution plots
# ---------------------------------------------------------------------------

def plot_distribution(data, title="Distribution", bins=80, ax=None):
    """Histogram + KDE with a normal overlay for comparison.

    Parameters
    ----------
    data : array-like
        Numeric data to plot.
    title : str
    bins : int
    ax : matplotlib.axes.Axes, optional

    Returns
    -------
    fig, ax
    """
    data = pd.Series(data).dropna()
    if ax is None:
        fig, ax = plt.subplots(figsize=(10, 5))
    else:
        fig = ax.figure

    sns.histplot(data, bins=bins, stat="density", alpha=0.5, ax=ax, label="Data")
    sns.kdeplot(data, ax=ax, color="steelblue", linewidth=2, label="KDE")

    # Normal overlay
    mu, sigma = data.mean(), data.std()
    x = np.linspace(data.min(), data.max(), 300)
    ax.plot(x, stats.norm.pdf(x, mu, sigma), "r--", linewidth=1.5,
            label=f"Normal(mu={mu:.4f}, sig={sigma:.4f})")

    ax.set_title(title)
    ax.legend()
    plt.tight_layout()
    return fig, ax


# ---------------------------------------------------------------------------
# Volatility surface
# ---------------------------------------------------------------------------

def plot_vol_surface(df, p_col="p_bucket", tau_col="tau_bucket", vol_col="vol",
                     title="Realized Volatility Surface"):
    """Plot a volatility surface as a heatmap.

    Parameters
    ----------
    df : pd.DataFrame
        Pivotable DataFrame with columns for p bucket, tau bucket, and vol.
    p_col, tau_col, vol_col : str
    title : str

    Returns
    -------
    fig, ax
    """
    pivot = df.pivot_table(index=p_col, columns=tau_col, values=vol_col)

    fig, ax = plt.subplots(figsize=(14, 8))
    sns.heatmap(pivot, annot=True, fmt=".4f", cmap="YlOrRd", ax=ax,
                cbar_kws={"label": "Realized Vol"})
    ax.set_title(title)
    ax.set_ylabel("Probability Level")
    ax.set_xlabel("Time to Expiry (tau)")
    plt.tight_layout()
    return fig, ax


def plot_vol_surface_3d(df, p_col="p_mid", tau_col="tau_mid", vol_col="vol",
                        title="Realized Volatility Surface (3D)"):
    """3D surface plot of volatility vs (p, tau).

    Parameters
    ----------
    df : pd.DataFrame
        Must contain numeric p_mid, tau_mid, and vol columns.

    Returns
    -------
    fig, ax
    """
    from mpl_toolkits.mplot3d import Axes3D  # noqa: F401

    pivot = df.pivot_table(index=p_col, columns=tau_col, values=vol_col)
    X, Y = np.meshgrid(pivot.columns.astype(float), pivot.index.astype(float))
    Z = pivot.values

    fig = plt.figure(figsize=(14, 9))
    ax = fig.add_subplot(111, projection="3d")
    ax.plot_surface(X, Y, Z, cmap="YlOrRd", alpha=0.85, edgecolor="k", linewidth=0.3)
    ax.set_xlabel("tau")
    ax.set_ylabel("p")
    ax.set_zlabel("Vol")
    ax.set_title(title)
    return fig, ax
