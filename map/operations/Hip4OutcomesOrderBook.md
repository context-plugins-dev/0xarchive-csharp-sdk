<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesOrderBook — operations

Accessor: `client.Hip4OutcomesOrderBook` · Source: `src/Xarchive0/Api/Hip4OutcomesOrderBook.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4L4Diffs

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4L4Diffs(GetHip4L4DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `V1HyperliquidHip4OrderbookL4DiffsResponse`
- **Error**: `ApiException<GetHip4L4DiffsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4L4DiffsRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4L4DiffsRequest.cs` |
| `V1HyperliquidHip4OrderbookL4DiffsResponse` | `src/Xarchive0/Models/V1HyperliquidHip4OrderbookL4DiffsResponse.cs` |
| `GetHip4L4DiffsError` | `src/Xarchive0/Errors/GetHip4L4DiffsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4L4History

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4L4History(GetHip4L4HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseL4OrderBookArray`
- **Error**: `ApiException<GetHip4L4HistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4L4HistoryRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4L4HistoryRequest.cs` |
| `ApiResponseL4OrderBookArray` | `src/Xarchive0/Models/ApiResponseL4OrderBookArray.cs` |
| `GetHip4L4HistoryError` | `src/Xarchive0/Errors/GetHip4L4HistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4L4Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4L4Orderbook(GetHip4L4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseL4OrderBook`
- **Error**: `ApiException<GetHip4L4OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4L4OrderbookRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4L4OrderbookRequest.cs` |
| `ApiResponseL4OrderBook` | `src/Xarchive0/Models/ApiResponseL4OrderBook.cs` |
| `GetHip4L4OrderbookError` | `src/Xarchive0/Errors/GetHip4L4OrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Orderbook(GetHip4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBook`
- **Error**: `ApiException<GetHip4OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4OrderbookRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4OrderbookRequest.cs` |
| `ApiResponseOrderBook` | `src/Xarchive0/Models/ApiResponseOrderBook.cs` |
| `GetHip4OrderbookError` | `src/Xarchive0/Errors/GetHip4OrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4OrderbookHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4OrderbookHistory(GetHip4OrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBookArray`
- **Error**: `ApiException<GetHip4OrderbookHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4OrderbookHistoryRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4OrderbookHistoryRequest.cs` |
| `ApiResponseOrderBookArray` | `src/Xarchive0/Models/ApiResponseOrderBookArray.cs` |
| `GetHip4OrderbookHistoryError` | `src/Xarchive0/Errors/GetHip4OrderbookHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

