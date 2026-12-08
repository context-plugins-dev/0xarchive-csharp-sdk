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
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidOrderbookRequest` | `src/Xarchive0/Requests/HyperliquidOrderBook/GetHyperliquidOrderbookRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOrderBook` | `src/Xarchive0/Models/ApiResponseOrderBook.cs` |
| `GetHyperliquidOrderbookError` | `src/Xarchive0/Errors/GetHyperliquidOrderbookError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidOrderbookHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidOrderbookHistory(GetHyperliquidOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBookArray`
- **Error**: `ApiException<GetHyperliquidOrderbookHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidOrderbookHistoryRequest` | `src/Xarchive0/Requests/HyperliquidOrderBook/GetHyperliquidOrderbookHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOrderBookArray` | `src/Xarchive0/Models/ApiResponseOrderBookArray.cs` |
| `GetHyperliquidOrderbookHistoryError` | `src/Xarchive0/Errors/GetHyperliquidOrderbookHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

