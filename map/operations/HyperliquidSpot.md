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
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotFreshnessRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotFreshnessRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseSpotFreshness` | `src/Xarchive0/Models/ApiResponseSpotFreshness.cs` |
| `GetHyperliquidSpotFreshnessError` | `src/Xarchive0/Errors/GetHyperliquidSpotFreshnessError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotL4Diffs

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotL4Diffs(GetHyperliquidSpotL4DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `V1HyperliquidSpotOrderbookL4DiffsResponse`
- **Error**: `ApiException<GetHyperliquidSpotL4DiffsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotL4DiffsRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotL4DiffsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidSpotOrderbookL4DiffsResponse` | `src/Xarchive0/Models/V1HyperliquidSpotOrderbookL4DiffsResponse.cs` |
| `GetHyperliquidSpotL4DiffsError` | `src/Xarchive0/Errors/GetHyperliquidSpotL4DiffsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotL4History

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotL4History(GetHyperliquidSpotL4HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseL4OrderBookArray`
- **Error**: `ApiException<GetHyperliquidSpotL4HistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotL4HistoryRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotL4HistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseL4OrderBookArray` | `src/Xarchive0/Models/ApiResponseL4OrderBookArray.cs` |
| `GetHyperliquidSpotL4HistoryError` | `src/Xarchive0/Errors/GetHyperliquidSpotL4HistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotL4Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotL4Orderbook(GetHyperliquidSpotL4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseL4OrderBook`
- **Error**: `ApiException<GetHyperliquidSpotL4OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotL4OrderbookRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotL4OrderbookRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseL4OrderBook` | `src/Xarchive0/Models/ApiResponseL4OrderBook.cs` |
| `GetHyperliquidSpotL4OrderbookError` | `src/Xarchive0/Errors/GetHyperliquidSpotL4OrderbookError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotOrderHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotOrderHistory(GetHyperliquidSpotOrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `V1HyperliquidSpotOrdersHistoryResponse`
- **Error**: `ApiException<GetHyperliquidSpotOrderHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotOrderHistoryRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotOrderHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidSpotOrdersHistoryResponse` | `src/Xarchive0/Models/V1HyperliquidSpotOrdersHistoryResponse.cs` |
| `GetHyperliquidSpotOrderHistoryError` | `src/Xarchive0/Errors/GetHyperliquidSpotOrderHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotOrderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotOrderbook(GetHyperliquidSpotOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBook`
- **Error**: `ApiException<GetHyperliquidSpotOrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotOrderbookRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotOrderbookRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOrderBook` | `src/Xarchive0/Models/ApiResponseOrderBook.cs` |
| `GetHyperliquidSpotOrderbookError` | `src/Xarchive0/Errors/GetHyperliquidSpotOrderbookError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotPair

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotPair(GetHyperliquidSpotPairRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseSpotPair`
- **Error**: `ApiException<GetHyperliquidSpotPairError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotPairRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotPairRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseSpotPair` | `src/Xarchive0/Models/ApiResponseSpotPair.cs` |
| `GetHyperliquidSpotPairError` | `src/Xarchive0/Errors/GetHyperliquidSpotPairError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotPairs

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotPairs(GetHyperliquidSpotPairsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseSpotPairArray`
- **Error**: `ApiException<GetHyperliquidSpotPairsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotPairsRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotPairsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseSpotPairArray` | `src/Xarchive0/Models/ApiResponseSpotPairArray.cs` |
| `GetHyperliquidSpotPairsError` | `src/Xarchive0/Errors/GetHyperliquidSpotPairsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotTrades(GetHyperliquidSpotTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `side` ← `Side`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetHyperliquidSpotTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotTradesRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotTradesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `SideBuy` | `src/Xarchive0/Models/Enums/SideBuy.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetHyperliquidSpotTradesError` | `src/Xarchive0/Errors/GetHyperliquidSpotTradesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotTwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotTwap(GetHyperliquidSpotTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseSpotTwapArray`
- **Error**: `ApiException<GetHyperliquidSpotTwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotTwapRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotTwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseSpotTwapArray` | `src/Xarchive0/Models/ApiResponseSpotTwapArray.cs` |
| `GetHyperliquidSpotTwapError` | `src/Xarchive0/Errors/GetHyperliquidSpotTwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidSpotUserTwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotUserTwap(GetHyperliquidSpotUserTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `User`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseSpotTwapArray`
- **Error**: `ApiException<GetHyperliquidSpotUserTwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotUserTwapRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotUserTwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseSpotTwapArray` | `src/Xarchive0/Models/ApiResponseSpotTwapArray.cs` |
| `GetHyperliquidSpotUserTwapError` | `src/Xarchive0/Errors/GetHyperliquidSpotUserTwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetSpotTradesRecent

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetSpotTradesRecent(GetSpotTradesRecentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `side` ← `Side`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetSpotTradesRecentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSpotTradesRecentRequest` | `src/Xarchive0/Requests/HyperliquidSpot/GetSpotTradesRecentRequest.cs` |
| `SideBuy` | `src/Xarchive0/Models/Enums/SideBuy.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetSpotTradesRecentError` | `src/Xarchive0/Errors/GetSpotTradesRecentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

