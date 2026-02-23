# kalshi_client

Thin Python wrapper around the official Kalshi SDK (`kalshi_python_sync`). Abstracts away demo vs live and groups the most common operations into a single class.

## Setup

```bash
pip install kalshi-python-sync cryptography
```

You need a Kalshi API key (RSA key pair). Generate one from:
- **Live:** https://kalshi.com/account/profile
- **Demo:** https://demo.kalshi.co/ (separate account + keys)

Save your private key `.pem` file somewhere safe.

## Quick Start

```python
from kalshi_client import KalshiWrapper

# Connect to demo (default)
client = KalshiWrapper(
    key_id="your-api-key-id",
    private_key_path="/path/to/private_key.pem",
    env="demo",  # or "live"
)

# Check your balance
balance = client.get_balance()
print(f"Available: ${balance.balance / 100:.2f}")

# Browse sports series
series = client.get_sports_series()
for s in series.series:
    print(f"{s.ticker}: {s.title}")

# Get live NBA events with markets
events = client.get_sports_events("SPORTS_NBA")
for ev in events.events:
    print(f"\n{ev.title}")
    for mkt in (ev.markets or []):
        print(f"  {mkt.title} | YES: {mkt.yes_bid}¢ / {mkt.yes_ask}¢")

# Place a bet: buy 5 YES contracts at 60¢
order = client.buy_yes("NBA_MRLaker12", contracts=5, price_cents=60)
print(f"Order {order.order.order_id}: {order.order.status}")

# Check your positions
positions = client.get_positions()
for p in positions.market_positions:
    print(f"{p.ticker}: {p.position} contracts")
```

## API Reference

### Account
| Method | Description |
|--------|-------------|
| `get_balance()` | Balance + portfolio value (cents) |
| `get_positions(ticker=, event_ticker=)` | Your open positions |
| `get_fills(ticker=, order_id=)` | Your trade executions |
| `get_settlements()` | Settlement history |

### Market Data
| Method | Description |
|--------|-------------|
| `get_sports_series()` | List sports series (NBA, NFL, etc.) |
| `get_sports_events(series_ticker)` | Events for a sports series |
| `get_sports_markets(series_ticker)` | Markets for a sports series |
| `get_event(event_ticker)` | Single event with markets |
| `get_market(ticker)` | Single market details |
| `get_orderbook(ticker)` | Full orderbook |
| `get_trades(ticker=)` | Recent public trades |
| `get_candlesticks(series, ticker)` | OHLC price history |

### Trading
| Method | Description |
|--------|-------------|
| `buy_yes(ticker, contracts, price_cents)` | Buy YES contracts |
| `buy_no(ticker, contracts, price_cents)` | Buy NO contracts |
| `sell_yes(ticker, contracts, price_cents)` | Sell YES contracts |
| `sell_no(ticker, contracts, price_cents)` | Sell NO contracts |
| `cancel_order(order_id)` | Cancel a resting order |
| `amend_order(order_id, price_cents=, count=)` | Modify a resting order |
| `get_order(order_id)` | Get order details |
| `get_resting_orders(ticker=)` | Your open orders |
| `batch_create_orders(orders)` | Place up to 20 orders |
| `batch_cancel_orders(order_ids)` | Cancel multiple orders |

### Switching Environments

```python
# Demo (safe, mock funds)
client = KalshiWrapper(key_id="...", private_key_path="...", env="demo")

# Live (real money)
client = KalshiWrapper(key_id="...", private_key_path="...", env="live")
```

Credentials are separate between demo and live — you need different API keys for each.

## Prices

All prices are in **cents** (1-99). A `yes_price` of 65 means $0.65 per contract.
- Contract resolves YES → pays $1.00
- Contract resolves NO → pays $0.00

So buying YES at 65¢ risks 65¢ to win 35¢ (implied probability: 65%).
