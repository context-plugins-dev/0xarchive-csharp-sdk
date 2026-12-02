<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidOrderBook — operations

Accessor: `client.HyperliquidOrderBook` · Source: `src/Xarchive0/Api/HyperliquidOrderBook.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidOrderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidOrderbook(GetHyperliquidOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBook`
- **Error**: `ApiException<GetHyperliquidOrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidOrderbookRequest` | `src/Xarchive0/Requests/HyperliquidOrderBook/GetHyperliquidOrderbookRequest.cs` |
| `ApiResponseOrderBook` | `src/Xarchive0/Models/ApiResponseOrderBook.cs` |
| `GetHyperliquidOrderbookError` | `src/Xarchive0/Errors/GetHyperliquidOrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidOrderbookHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidOrderbookHistory(GetHyperliquidOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBookArray`
- **Error**: `ApiException<GetHyperliquidOrderbookHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidOrderbookHistoryRequest` | `src/Xarchive0/Requests/HyperliquidOrderBook/GetHyperliquidOrderbookHistoryRequest.cs` |
| `ApiResponseOrderBookArray` | `src/Xarchive0/Models/ApiResponseOrderBookArray.cs` |
| `GetHyperliquidOrderbookHistoryError` | `src/Xarchive0/Errors/GetHyperliquidOrderbookHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

