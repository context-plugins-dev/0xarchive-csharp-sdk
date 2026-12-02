<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidL4OrderBook — operations

Accessor: `client.HyperliquidL4OrderBook` · Source: `src/Xarchive0/Api/HyperliquidL4OrderBook.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidL4Diffs

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidL4Diffs(GetHyperliquidL4DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `V1HyperliquidOrderbookL4DiffsResponse`
- **Error**: `ApiException<GetHyperliquidL4DiffsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidL4DiffsRequest` | `src/Xarchive0/Requests/HyperliquidL4OrderBook/GetHyperliquidL4DiffsRequest.cs` |
| `V1HyperliquidOrderbookL4DiffsResponse` | `src/Xarchive0/Models/V1HyperliquidOrderbookL4DiffsResponse.cs` |
| `GetHyperliquidL4DiffsError` | `src/Xarchive0/Errors/GetHyperliquidL4DiffsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidL4History

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidL4History(GetHyperliquidL4HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseL4OrderBookArray`
- **Error**: `ApiException<GetHyperliquidL4HistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidL4HistoryRequest` | `src/Xarchive0/Requests/HyperliquidL4OrderBook/GetHyperliquidL4HistoryRequest.cs` |
| `ApiResponseL4OrderBookArray` | `src/Xarchive0/Models/ApiResponseL4OrderBookArray.cs` |
| `GetHyperliquidL4HistoryError` | `src/Xarchive0/Errors/GetHyperliquidL4HistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidL4Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidL4Orderbook(GetHyperliquidL4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseL4OrderBook`
- **Error**: `ApiException<GetHyperliquidL4OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidL4OrderbookRequest` | `src/Xarchive0/Requests/HyperliquidL4OrderBook/GetHyperliquidL4OrderbookRequest.cs` |
| `ApiResponseL4OrderBook` | `src/Xarchive0/Models/ApiResponseL4OrderBook.cs` |
| `GetHyperliquidL4OrderbookError` | `src/Xarchive0/Errors/GetHyperliquidL4OrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

