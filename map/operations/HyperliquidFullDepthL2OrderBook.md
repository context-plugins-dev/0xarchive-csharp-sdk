<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidFullDepthL2OrderBook — operations

Accessor: `client.HyperliquidFullDepthL2OrderBook` · Source: `src/Xarchive0/Api/HyperliquidFullDepthL2OrderBook.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidFullDepthL2Diffs

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidFullDepthL2Diffs(GetHyperliquidFullDepthL2DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseL2OrderBookDiffArray`
- **Error**: `ApiException<GetHyperliquidFullDepthL2DiffsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidFullDepthL2DiffsRequest` | `src/Xarchive0/Requests/HyperliquidFullDepthL2OrderBook/GetHyperliquidFullDepthL2DiffsRequest.cs` |
| `ApiResponseL2OrderBookDiffArray` | `src/Xarchive0/Models/ApiResponseL2OrderBookDiffArray.cs` |
| `GetHyperliquidFullDepthL2DiffsError` | `src/Xarchive0/Errors/GetHyperliquidFullDepthL2DiffsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidFullDepthL2History

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidFullDepthL2History(GetHyperliquidFullDepthL2HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseFullDepthL2OrderBookArray`
- **Error**: `ApiException<GetHyperliquidFullDepthL2HistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidFullDepthL2HistoryRequest` | `src/Xarchive0/Requests/HyperliquidFullDepthL2OrderBook/GetHyperliquidFullDepthL2HistoryRequest.cs` |
| `ApiResponseFullDepthL2OrderBookArray` | `src/Xarchive0/Models/ApiResponseFullDepthL2OrderBookArray.cs` |
| `GetHyperliquidFullDepthL2HistoryError` | `src/Xarchive0/Errors/GetHyperliquidFullDepthL2HistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidFullDepthL2Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidFullDepthL2Orderbook(GetHyperliquidFullDepthL2OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseFullDepthL2OrderBook`
- **Error**: `ApiException<GetHyperliquidFullDepthL2OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidFullDepthL2OrderbookRequest` | `src/Xarchive0/Requests/HyperliquidFullDepthL2OrderBook/GetHyperliquidFullDepthL2OrderbookRequest.cs` |
| `ApiResponseFullDepthL2OrderBook` | `src/Xarchive0/Models/ApiResponseFullDepthL2OrderBook.cs` |
| `GetHyperliquidFullDepthL2OrderbookError` | `src/Xarchive0/Errors/GetHyperliquidFullDepthL2OrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

