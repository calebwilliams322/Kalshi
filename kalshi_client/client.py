"""
Kalshi API wrapper — thin layer over the official SDK.
Abstracts away demo vs live and groups the most common operations.
"""

import uuid
from typing import Optional

import requests as _requests

from kalshi_python_sync import (
    Configuration,
    KalshiClient,
    KalshiAuth,
    MarketApi,
    EventsApi,
    OrdersApi,
    PortfolioApi,
    CreateOrderRequest,
    BatchCreateOrdersRequest,
    BatchCancelOrdersRequest,
    BatchCancelOrdersRequestOrder,
    AmendOrderRequest,
)

from .config import ENVIRONMENTS


class KalshiWrapper:
    """
    Unified client for the Kalshi API (demo or live).

    Usage:
        client = KalshiWrapper(
            key_id="your-key-id",
            private_key_path="path/to/private_key.pem",
            env="demo",  # or "live"
        )
        balance = client.get_balance()
        markets = client.get_sports_markets()
    """

    def __init__(self, key_id: str, private_key_path: str, env: str = "demo"):
        if env not in ENVIRONMENTS:
            raise ValueError(f"env must be 'demo' or 'live', got '{env}'")

        self.env = env
        urls = ENVIRONMENTS[env]

        config = Configuration(host=urls["rest"])
        self._api_client = KalshiClient(config)

        with open(private_key_path, "r") as f:
            private_key_pem = f.read()
        self._api_client.kalshi_auth = KalshiAuth(key_id, private_key_pem)

        self.markets = MarketApi(self._api_client)
        self.events = EventsApi(self._api_client)
        self.orders = OrdersApi(self._api_client)
        self.portfolio = PortfolioApi(self._api_client)

        self.ws_url = urls["ws"]

    # ------------------------------------------------------------------ #
    #  Account / Portfolio
    # ------------------------------------------------------------------ #

    def get_balance(self):
        """Get account balance and portfolio value (values in cents)."""
        return self.portfolio.get_balance()

    def get_positions(self, *, ticker: Optional[str] = None,
                      event_ticker: Optional[str] = None, limit: int = 100):
        """Get your current positions across markets."""
        return self.portfolio.get_positions(
            ticker=ticker, event_ticker=event_ticker,
            limit=limit, count_filter="position",
        )

    def get_fills(self, *, ticker: Optional[str] = None,
                  order_id: Optional[str] = None, limit: int = 100):
        """Get your recent trade fills (executions)."""
        return self.portfolio.get_fills(
            ticker=ticker, order_id=order_id, limit=limit,
        )

    def get_settlements(self, *, limit: int = 100):
        """Get your settlement history."""
        return self.portfolio.get_settlements(limit=limit)

    # ------------------------------------------------------------------ #
    #  Market Data
    # ------------------------------------------------------------------ #

    def get_events(self, *, series_ticker: Optional[str] = None,
                   status: str = "open", with_nested_markets: bool = True,
                   limit: int = 100):
        """Get events, optionally filtered by series and status."""
        return self.events.get_events(
            series_ticker=series_ticker, status=status,
            with_nested_markets=with_nested_markets, limit=limit,
        )

    def get_event(self, event_ticker: str, *, with_nested_markets: bool = True):
        """Get a single event by ticker."""
        return self.events.get_event(
            event_ticker=event_ticker,
            with_nested_markets=with_nested_markets,
        )

    def get_market(self, ticker: str):
        """Get a single market by ticker."""
        return self.markets.get_market(ticker=ticker)

    def get_markets(self, *, series_ticker: Optional[str] = None,
                    event_ticker: Optional[str] = None,
                    status: Optional[str] = None, tickers: Optional[str] = None,
                    limit: int = 100):
        """Get markets with optional filters."""
        return self.markets.get_markets(
            series_ticker=series_ticker, event_ticker=event_ticker,
            status=status, tickers=tickers, limit=limit,
        )

    def get_orderbook(self, ticker: str, *, depth: Optional[int] = None):
        """Get the full orderbook for a market."""
        url = f"{self._api_client.configuration.host}/markets/{ticker}/orderbook"
        params = {}
        if depth is not None:
            params["depth"] = depth
        return _requests.get(url, params=params).json().get("orderbook", {})

    def get_trades(self, *, ticker: Optional[str] = None, limit: int = 100):
        """Get recent public trades for a market."""
        return self.markets.get_trades(ticker=ticker, limit=limit)

    def get_candlesticks(self, series_ticker: str, ticker: str, *,
                         start_ts: int, end_ts: int, period_interval: int = 1):
        """Get candlestick (OHLC) data for a market. start_ts/end_ts are unix timestamps."""
        return self.markets.get_market_candlesticks(
            series_ticker=series_ticker, ticker=ticker,
            start_ts=start_ts, end_ts=end_ts,
            period_interval=period_interval,
        )

    # ------------------------------------------------------------------ #
    #  Trading
    # ------------------------------------------------------------------ #

    def buy_yes(self, ticker: str, contracts: int, price_cents: int, *,
                order_type: str = "limit", client_order_id: Optional[str] = None):
        """Buy YES contracts in a market. Price is in cents (1-99)."""
        return self._place_order(
            ticker=ticker, action="buy", side="yes",
            count=contracts, price_cents=price_cents,
            order_type=order_type, client_order_id=client_order_id,
        )

    def buy_no(self, ticker: str, contracts: int, price_cents: int, *,
               order_type: str = "limit", client_order_id: Optional[str] = None):
        """Buy NO contracts in a market. Price is in cents (1-99)."""
        return self._place_order(
            ticker=ticker, action="buy", side="no",
            count=contracts, price_cents=price_cents,
            order_type=order_type, client_order_id=client_order_id,
        )

    def sell_yes(self, ticker: str, contracts: int, price_cents: int, *,
                 order_type: str = "limit", client_order_id: Optional[str] = None):
        """Sell YES contracts you hold. Price is in cents (1-99)."""
        return self._place_order(
            ticker=ticker, action="sell", side="yes",
            count=contracts, price_cents=price_cents,
            order_type=order_type, client_order_id=client_order_id,
        )

    def sell_no(self, ticker: str, contracts: int, price_cents: int, *,
                order_type: str = "limit", client_order_id: Optional[str] = None):
        """Sell NO contracts you hold. Price is in cents (1-99)."""
        return self._place_order(
            ticker=ticker, action="sell", side="no",
            count=contracts, price_cents=price_cents,
            order_type=order_type, client_order_id=client_order_id,
        )

    def cancel_order(self, order_id: str):
        """Cancel a resting order by ID."""
        return self.orders.cancel_order(order_id=order_id)

    def amend_order(self, order_id: str, *, price_cents: Optional[int] = None,
                    count: Optional[int] = None):
        """Amend a resting order's price and/or quantity."""
        req = AmendOrderRequest(
            **{k: v for k, v in {
                "yes_price": price_cents,
                "count": count,
            }.items() if v is not None}
        )
        return self.orders.amend_order(order_id=order_id, amend_order_request=req)

    def get_order(self, order_id: str):
        """Get details for a specific order."""
        return self.orders.get_order(order_id=order_id)

    def get_orders(self, *, ticker: Optional[str] = None,
                   status: Optional[str] = None, limit: int = 100):
        """List your orders, optionally filtered."""
        return self.orders.get_orders(
            ticker=ticker, status=status, limit=limit,
        )

    def get_resting_orders(self, *, ticker: Optional[str] = None):
        """Shortcut: get only your open/resting orders."""
        return self.get_orders(ticker=ticker, status="resting")

    # ------------------------------------------------------------------ #
    #  Batch Operations
    # ------------------------------------------------------------------ #

    def batch_create_orders(self, orders: list[dict]):
        """
        Place multiple orders at once (max 20).
        Each dict should have: ticker, action, side, count, yes_price or no_price, type.
        """
        order_requests = []
        for o in orders:
            if "client_order_id" not in o:
                o["client_order_id"] = str(uuid.uuid4())
            order_requests.append(CreateOrderRequest(**o))
        req = BatchCreateOrdersRequest(orders=order_requests)
        return self.orders.batch_create_orders(batch_create_orders_request=req)

    def batch_cancel_orders(self, order_ids: list[str]):
        """Cancel multiple orders at once (cheaper rate limit cost)."""
        cancel_reqs = [BatchCancelOrdersRequestOrder(order_id=oid) for oid in order_ids]
        req = BatchCancelOrdersRequest(orders=cancel_reqs)
        return self.orders.batch_cancel_orders(batch_cancel_orders_request=req)

    # ------------------------------------------------------------------ #
    #  Internal
    # ------------------------------------------------------------------ #

    def _place_order(self, *, ticker: str, action: str, side: str,
                     count: int, price_cents: int, order_type: str,
                     client_order_id: Optional[str] = None):
        coid = client_order_id or str(uuid.uuid4())
        price_key = "yes_price" if side == "yes" else "no_price"
        req = CreateOrderRequest(
            ticker=ticker,
            action=action,
            side=side,
            count=count,
            type=order_type,
            client_order_id=coid,
            **{price_key: price_cents},
        )
        return self.orders.create_order(create_order_request=req)
