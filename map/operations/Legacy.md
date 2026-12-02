<!-- Generated file — do not edit; regenerated with the SDK. -->

# Legacy — operations

Accessor: `client.Legacy` · Source: `src/Xarchive0/Api/Legacy.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentFunding

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentFunding(GetCurrentFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseFundingRate`
- **Error**: `ApiException<GetCurrentFundingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentFundingRequest` | `src/Xarchive0/Requests/Legacy/GetCurrentFundingRequest.cs` |
| `ApiResponseFundingRate` | `src/Xarchive0/Models/ApiResponseFundingRate.cs` |
| `GetCurrentFundingError` | `src/Xarchive0/Errors/GetCurrentFundingError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetCurrentOpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentOpenInterest(GetCurrentOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseOpenInterest`
- **Error**: `ApiException<GetCurrentOpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentOpenInterestRequest` | `src/Xarchive0/Requests/Legacy/GetCurrentOpenInterestRequest.cs` |
| `ApiResponseOpenInterest` | `src/Xarchive0/Models/ApiResponseOpenInterest.cs` |
| `GetCurrentOpenInterestError` | `src/Xarchive0/Errors/GetCurrentOpenInterestError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetFundingHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetFundingHistory(GetFundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseFundingRateArray`
- **Error**: `ApiException<GetFundingHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFundingHistoryRequest` | `src/Xarchive0/Requests/Legacy/GetFundingHistoryRequest.cs` |
| `ApiResponseFundingRateArray` | `src/Xarchive0/Models/ApiResponseFundingRateArray.cs` |
| `GetFundingHistoryError` | `src/Xarchive0/Errors/GetFundingHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetInstrument

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetInstrument(GetInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseInstrument`
- **Error**: `ApiException<GetInstrumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstrumentRequest` | `src/Xarchive0/Requests/Legacy/GetInstrumentRequest.cs` |
| `ApiResponseInstrument` | `src/Xarchive0/Models/ApiResponseInstrument.cs` |
| `GetInstrumentError` | `src/Xarchive0/Errors/GetInstrumentError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetOpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetOpenInterest(GetOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseOpenInterestArray`
- **Error**: `ApiException<GetOpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOpenInterestRequest` | `src/Xarchive0/Requests/Legacy/GetOpenInterestRequest.cs` |
| `ApiResponseOpenInterestArray` | `src/Xarchive0/Models/ApiResponseOpenInterestArray.cs` |
| `GetOpenInterestError` | `src/Xarchive0/Errors/GetOpenInterestError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetOrderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetOrderbook(GetOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBook`
- **Error**: `ApiException<GetOrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOrderbookRequest` | `src/Xarchive0/Requests/Legacy/GetOrderbookRequest.cs` |
| `ApiResponseOrderBook` | `src/Xarchive0/Models/ApiResponseOrderBook.cs` |
| `GetOrderbookError` | `src/Xarchive0/Errors/GetOrderbookError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetOrderbookHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetOrderbookHistory(GetOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBookArray`
- **Error**: `ApiException<GetOrderbookHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOrderbookHistoryRequest` | `src/Xarchive0/Requests/Legacy/GetOrderbookHistoryRequest.cs` |
| `ApiResponseOrderBookArray` | `src/Xarchive0/Models/ApiResponseOrderBookArray.cs` |
| `GetOrderbookHistoryError` | `src/Xarchive0/Errors/GetOrderbookHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetTrades(GetTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTradesRequest` | `src/Xarchive0/Requests/Legacy/GetTradesRequest.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetTradesError` | `src/Xarchive0/Errors/GetTradesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetTradesCursor

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetTradesCursor(GetTradesCursorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetTradesCursorError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTradesCursorRequest` | `src/Xarchive0/Requests/Legacy/GetTradesCursorRequest.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetTradesCursorError` | `src/Xarchive0/Errors/GetTradesCursorError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### ListInstruments

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListInstruments(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseInstrumentArray`
- **Error**: `ApiException<ListInstrumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiResponseInstrumentArray` | `src/Xarchive0/Models/ApiResponseInstrumentArray.cs` |
| `ListInstrumentsError` | `src/Xarchive0/Errors/ListInstrumentsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

