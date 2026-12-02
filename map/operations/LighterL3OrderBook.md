<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterL3OrderBook — operations

Accessor: `client.LighterL3OrderBook` · Source: `src/Xarchive0/Api/LighterL3OrderBook.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLighterL3Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterL3Orderbook(GetLighterL3OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `account` ← `Account`, `depth` ← `Depth`
- **Returns**: `ApiResponseL3OrderBook`
- **Error**: `ApiException<GetLighterL3OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterL3OrderbookRequest` | `src/Xarchive0/Requests/LighterL3OrderBook/GetLighterL3OrderbookRequest.cs` |
| `ApiResponseL3OrderBook` | `src/Xarchive0/Models/ApiResponseL3OrderBook.cs` |
| `GetLighterL3OrderbookError` | `src/Xarchive0/Errors/GetLighterL3OrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetLighterL3OrderbookHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterL3OrderbookHistory(GetLighterL3OrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `granularity` ← `Granularity`, `account` ← `Account`
- **Returns**: `ApiResponseL3OrderBookArray`
- **Error**: `ApiException<GetLighterL3OrderbookHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterL3OrderbookHistoryRequest` | `src/Xarchive0/Requests/LighterL3OrderBook/GetLighterL3OrderbookHistoryRequest.cs` |
| `Granularity0XArchiveLighterL3OrderBookApi` | `src/Xarchive0/Models/Enums/Granularity0XArchiveLighterL3OrderBookApi.cs` |
| `ApiResponseL3OrderBookArray` | `src/Xarchive0/Models/ApiResponseL3OrderBookArray.cs` |
| `GetLighterL3OrderbookHistoryError` | `src/Xarchive0/Errors/GetLighterL3OrderbookHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

