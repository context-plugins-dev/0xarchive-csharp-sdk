<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsOrderBook — operations

Accessor: `client.Hip3BuilderPerpsOrderBook` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsOrderBook.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Orderbook(GetHip3OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBook`
- **Error**: `ApiException<GetHip3OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3OrderbookRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrderBook/GetHip3OrderbookRequest.cs` |
| `ApiResponseOrderBook` | `src/Xarchive0/Models/ApiResponseOrderBook.cs` |
| `GetHip3OrderbookError` | `src/Xarchive0/Errors/GetHip3OrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip3OrderbookHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3OrderbookHistory(GetHip3OrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBookArray`
- **Error**: `ApiException<GetHip3OrderbookHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3OrderbookHistoryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrderBook/GetHip3OrderbookHistoryRequest.cs` |
| `ApiResponseOrderBookArray` | `src/Xarchive0/Models/ApiResponseOrderBookArray.cs` |
| `GetHip3OrderbookHistoryError` | `src/Xarchive0/Errors/GetHip3OrderbookHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

