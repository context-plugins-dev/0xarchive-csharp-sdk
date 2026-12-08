<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidSpotOrderBook — operations

Accessor: `client.HyperliquidSpotOrderBook` · Source: `src/Xarchive0/Api/HyperliquidSpotOrderBook.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidSpotOrderbookHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSpotOrderbookHistory(GetHyperliquidSpotOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBookArray`
- **Error**: `ApiException<GetHyperliquidSpotOrderbookHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSpotOrderbookHistoryRequest` | `src/Xarchive0/Requests/HyperliquidSpotOrderBook/GetHyperliquidSpotOrderbookHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOrderBookArray` | `src/Xarchive0/Models/ApiResponseOrderBookArray.cs` |
| `GetHyperliquidSpotOrderbookHistoryError` | `src/Xarchive0/Errors/GetHyperliquidSpotOrderbookHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

