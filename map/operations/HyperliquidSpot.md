<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidSpot — operations

Accessor: `client.HyperliquidSpot` · Source: `src/Xarchive0/Api/HyperliquidSpot.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidSpotFreshness

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotFreshness(GetHyperliquidSpotFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseSpotFreshness`
- **Error**: `ApiException<GetHyperliquidSpotFreshnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotFreshnessRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotFreshnessRequest.cs` |
| `ApiResponseSpotFreshness` | `src/Xarchive0/Models/ApiResponseSpotFreshness.cs` |
| `GetHyperliquidSpotFreshnessError` | `src/Xarchive0/Errors/GetHyperliquidSpotFreshnessError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotL4Diffs

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotL4Diffs(GetHyperliquidSpotL4DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `V1HyperliquidSpotOrderbookL4DiffsResponse`
- **Error**: `ApiException<GetHyperliquidSpotL4DiffsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotL4DiffsRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotL4DiffsRequest.cs` |
| `V1HyperliquidSpotOrderbookL4DiffsResponse` | `src/Xarchive0/Models/V1HyperliquidSpotOrderbookL4DiffsResponse.cs` |
| `GetHyperliquidSpotL4DiffsError` | `src/Xarchive0/Errors/GetHyperliquidSpotL4DiffsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotL4History

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotL4History(GetHyperliquidSpotL4HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseL4OrderBookArray`
- **Error**: `ApiException<GetHyperliquidSpotL4HistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotL4HistoryRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotL4HistoryRequest.cs` |
| `ApiResponseL4OrderBookArray` | `src/Xarchive0/Models/ApiResponseL4OrderBookArray.cs` |
| `GetHyperliquidSpotL4HistoryError` | `src/Xarchive0/Errors/GetHyperliquidSpotL4HistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotL4Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotL4Orderbook(GetHyperliquidSpotL4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseL4OrderBook`
- **Error**: `ApiException<GetHyperliquidSpotL4OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotL4OrderbookRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotL4OrderbookRequest.cs` |
| `ApiResponseL4OrderBook` | `src/Xarchive0/Models/ApiResponseL4OrderBook.cs` |
| `GetHyperliquidSpotL4OrderbookError` | `src/Xarchive0/Errors/GetHyperliquidSpotL4OrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotOrderHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotOrderHistory(GetHyperliquidSpotOrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `V1HyperliquidSpotOrdersHistoryResponse`
- **Error**: `ApiException<GetHyperliquidSpotOrderHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotOrderHistoryRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotOrderHistoryRequest.cs` |
| `V1HyperliquidSpotOrdersHistoryResponse` | `src/Xarchive0/Models/V1HyperliquidSpotOrdersHistoryResponse.cs` |
| `GetHyperliquidSpotOrderHistoryError` | `src/Xarchive0/Errors/GetHyperliquidSpotOrderHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotOrderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotOrderbook(GetHyperliquidSpotOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBook`
- **Error**: `ApiException<GetHyperliquidSpotOrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotOrderbookRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotOrderbookRequest.cs` |
| `TimestampModel` | `src/Xarchive0/Models/AnyOf/TimestampModel.cs` |
| `ApiResponseOrderBook` | `src/Xarchive0/Models/ApiResponseOrderBook.cs` |
| `GetHyperliquidSpotOrderbookError` | `src/Xarchive0/Errors/GetHyperliquidSpotOrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotPair

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotPair(GetHyperliquidSpotPairRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseSpotPair`
- **Error**: `ApiException<GetHyperliquidSpotPairError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotPairRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotPairRequest.cs` |
| `ApiResponseSpotPair` | `src/Xarchive0/Models/ApiResponseSpotPair.cs` |
| `GetHyperliquidSpotPairError` | `src/Xarchive0/Errors/GetHyperliquidSpotPairError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotPairs

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotPairs(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseSpotPairArray`
- **Error**: `ApiException<GetHyperliquidSpotPairsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiResponseSpotPairArray` | `src/Xarchive0/Models/ApiResponseSpotPairArray.cs` |
| `GetHyperliquidSpotPairsError` | `src/Xarchive0/Errors/GetHyperliquidSpotPairsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotTrades(GetHyperliquidSpotTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetHyperliquidSpotTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotTradesRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotTradesRequest.cs` |
| `Start` | `src/Xarchive0/Models/AnyOf/Start.cs` |
| `End` | `src/Xarchive0/Models/AnyOf/End.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetHyperliquidSpotTradesError` | `src/Xarchive0/Errors/GetHyperliquidSpotTradesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotTwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotTwap(GetHyperliquidSpotTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseSpotTwapArray`
- **Error**: `ApiException<GetHyperliquidSpotTwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotTwapRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotTwapRequest.cs` |
| `Start` | `src/Xarchive0/Models/AnyOf/Start.cs` |
| `End` | `src/Xarchive0/Models/AnyOf/End.cs` |
| `ApiResponseSpotTwapArray` | `src/Xarchive0/Models/ApiResponseSpotTwapArray.cs` |
| `GetHyperliquidSpotTwapError` | `src/Xarchive0/Errors/GetHyperliquidSpotTwapError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSpotUserTwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotUserTwap(GetHyperliquidSpotUserTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `User`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseSpotTwapArray`
- **Error**: `ApiException<GetHyperliquidSpotUserTwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotUserTwapRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotUserTwapRequest.cs` |
| `Start` | `src/Xarchive0/Models/AnyOf/Start.cs` |
| `End` | `src/Xarchive0/Models/AnyOf/End.cs` |
| `ApiResponseSpotTwapArray` | `src/Xarchive0/Models/ApiResponseSpotTwapArray.cs` |
| `GetHyperliquidSpotUserTwapError` | `src/Xarchive0/Errors/GetHyperliquidSpotUserTwapError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetSpotTradesRecent

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetSpotTradesRecent(GetSpotTradesRecentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetSpotTradesRecentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSpotTradesRecentRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetSpotTradesRecentRequest.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetSpotTradesRecentError` | `src/Xarchive0/Errors/GetSpotTradesRecentError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

