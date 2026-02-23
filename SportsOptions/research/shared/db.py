"""Database connection and query helpers for the sportsoptions PostgreSQL database."""

import pandas as pd
from sqlalchemy import create_engine, text

_ENGINE = None
CONNECTION_STRING = "postgresql://calebwilliams@localhost:5432/sportsoptions"


def get_engine():
    """Return a singleton SQLAlchemy engine."""
    global _ENGINE
    if _ENGINE is None:
        _ENGINE = create_engine(CONNECTION_STRING)
    return _ENGINE


def load_markets(series=None, status=None):
    """Load market metadata joined with event context.

    Parameters
    ----------
    series : str or list[str], optional
        Filter by kalshi_series (e.g. 'KXNBAGAME', 'KXNBASPREAD').
    status : str or list[str], optional
        Filter by market status (e.g. 'Settled', 'Active').

    Returns
    -------
    pd.DataFrame
    """
    query = """
        SELECT
            m.id AS market_id,
            m.kalshi_ticker,
            m.market_type,
            m.title,
            m.subtitle,
            m.threshold,
            m.threshold_unit,
            m.stat_type,
            m.yes_ask,
            m.yes_bid,
            m.last_price,
            m.volume,
            m.open_interest,
            m.status,
            m.settlement_value,
            m.settled_at,
            m.open_time,
            m.close_time,
            m.expiration_time,
            e.id AS event_id,
            e.kalshi_event_ticker,
            e.kalshi_series,
            e.event_type,
            e.data_regime AS event_data_regime,
            e.season,
            e.scheduled_start,
            e.scheduled_end
        FROM markets m
        JOIN events e ON m.event_id = e.id
        WHERE 1=1
    """
    params = {}

    if series is not None:
        if isinstance(series, str):
            series = [series]
        query += " AND e.kalshi_series = ANY(:series)"
        params["series"] = series

    if status is not None:
        if isinstance(status, str):
            status = [status]
        query += " AND m.status = ANY(:status)"
        params["status"] = status

    query += " ORDER BY m.id"

    with get_engine().connect() as conn:
        return pd.read_sql(text(query), conn, params=params)


def load_candlesticks(market_id=None, series=None, interval_minutes=1):
    """Load candlestick data, optionally filtered by market or series.

    Parameters
    ----------
    market_id : int or list[int], optional
        Filter by specific market ID(s).
    series : str or list[str], optional
        Filter by kalshi_series via events join.
    interval_minutes : int, default 1
        Candlestick interval to load.

    Returns
    -------
    pd.DataFrame
    """
    query = """
        SELECT
            c.id,
            c.market_id,
            c.period_end,
            c.interval_minutes,
            c.price_open,
            c.price_high,
            c.price_low,
            c.price_close,
            c.yes_ask_open,
            c.yes_ask_close,
            c.yes_bid_open,
            c.yes_bid_close,
            c.volume,
            c.open_interest,
            c.data_regime,
            c.time_to_expiry_sec
        FROM candlesticks c
    """
    joins = ""
    conditions = ["c.interval_minutes = :interval_minutes"]
    params = {"interval_minutes": interval_minutes}

    if series is not None:
        if isinstance(series, str):
            series = [series]
        joins += " JOIN markets m ON c.market_id = m.id JOIN events e ON m.event_id = e.id"
        conditions.append("e.kalshi_series = ANY(:series)")
        params["series"] = series

    if market_id is not None:
        if isinstance(market_id, int):
            market_id = [market_id]
        conditions.append("c.market_id = ANY(:market_id)")
        params["market_id"] = market_id

    query += joins
    if conditions:
        query += " WHERE " + " AND ".join(conditions)
    query += " ORDER BY c.market_id, c.period_end"

    with get_engine().connect() as conn:
        df = pd.read_sql(text(query), conn, params=params)
    if "period_end" in df.columns:
        df["period_end"] = pd.to_datetime(df["period_end"], utc=True)
    return df


def load_probability_paths(market_id=None, series=None, regime=None, resample="5min"):
    """Load probability path data with optional filters.

    Parameters
    ----------
    market_id : int or list[int], optional
        Filter by specific market ID(s).
    series : str or list[str], optional
        Filter by kalshi_series via events join.
    regime : str or list[str], optional
        Filter by data_regime (e.g. 'PreGame', 'Live').
    resample : str, default '5min'
        Resample interval filter (matches resample_interval column).

    Returns
    -------
    pd.DataFrame
    """
    query = """
        SELECT
            pp.id,
            pp.market_id,
            pp.t,
            pp.tau,
            pp.tau_fraction,
            pp.p,
            pp.logit_p,
            pp.log_odds,
            pp.dp,
            pp.dp_squared,
            pp.d_logit,
            pp.realized_vol_20,
            pp.realized_vol_50,
            pp.data_regime,
            pp.resample_interval
        FROM probability_paths pp
    """
    joins = ""
    conditions = []
    params = {}

    if resample is not None:
        conditions.append("pp.resample_interval = :resample")
        params["resample"] = resample

    if series is not None:
        if isinstance(series, str):
            series = [series]
        joins += " JOIN markets m ON pp.market_id = m.id JOIN events e ON m.event_id = e.id"
        conditions.append("e.kalshi_series = ANY(:series)")
        params["series"] = series

    if market_id is not None:
        if isinstance(market_id, int):
            market_id = [market_id]
        conditions.append("pp.market_id = ANY(:market_id)")
        params["market_id"] = market_id

    if regime is not None:
        if isinstance(regime, str):
            regime = [regime]
        conditions.append("pp.data_regime = ANY(:regime)")
        params["regime"] = regime

    query += joins
    if conditions:
        query += " WHERE " + " AND ".join(conditions)
    query += " ORDER BY pp.market_id, pp.t"

    with get_engine().connect() as conn:
        df = pd.read_sql(text(query), conn, params=params)
    if "t" in df.columns:
        df["t"] = pd.to_datetime(df["t"], utc=True)
    return df


def execute_query(query, params=None):
    """Execute an arbitrary SQL query and return a DataFrame."""
    with get_engine().connect() as conn:
        return pd.read_sql(text(query), conn, params=params or {})


def write_jump_detections(df):
    """Write jump detection results to the jump_detections table.

    Parameters
    ----------
    df : pd.DataFrame
        Must contain columns: market_id, detected_at, jump_size, method.
        Optional: pre_jump_price, post_jump_price, logit_jump_size,
                  test_statistic, p_value, metadata.
    """
    required = {"market_id", "detected_at", "jump_size", "method"}
    missing = required - set(df.columns)
    if missing:
        raise ValueError(f"Missing required columns: {missing}")

    df.to_sql("jump_detections", get_engine(), if_exists="append", index=False)


def write_model_fits(df):
    """Write model calibration results to the model_fits table.

    Parameters
    ----------
    df : pd.DataFrame
        Must contain columns: model_name, parameters.
        Optional: market_id, model_version, log_likelihood, aic, bic,
                  n_observations, residual_stats, fit_start, fit_end,
                  data_regime, sport_code, market_type_filter, notes, metadata.
    """
    required = {"model_name", "parameters"}
    missing = required - set(df.columns)
    if missing:
        raise ValueError(f"Missing required columns: {missing}")

    df.to_sql("model_fits", get_engine(), if_exists="append", index=False)
