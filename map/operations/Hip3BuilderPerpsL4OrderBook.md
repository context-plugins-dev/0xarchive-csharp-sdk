<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsL4OrderBook — operations

Accessor: `client.Hip3BuilderPerpsL4OrderBook` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsL4OrderBook.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3L4Diffs

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3L4Diffs(GetHip3L4DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `V1HyperliquidHip3OrderbookL4DiffsResponse`
- **Error**: `ApiException<GetHip3L4DiffsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3L4DiffsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsL4OrderBook/GetHip3L4DiffsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidHip3OrderbookL4DiffsResponse` | `src/Xarchive0/Models/V1HyperliquidHip3OrderbookL4DiffsResponse.cs` |
| `GetHip3L4DiffsError` | `src/Xarchive0/Errors/GetHip3L4DiffsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3L4History

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3L4History(GetHip3L4HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseL4OrderBookArray`
- **Error**: `ApiException<GetHip3L4HistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3L4HistoryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsL4OrderBook/GetHip3L4HistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseL4OrderBookArray` | `src/Xarchive0/Models/ApiResponseL4OrderBookArray.cs` |
| `GetHip3L4HistoryError` | `src/Xarchive0/Errors/GetHip3L4HistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3L4Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3L4Orderbook(GetHip3L4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseL4OrderBook`
- **Error**: `ApiException<GetHip3L4OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3L4OrderbookRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsL4OrderBook/GetHip3L4OrderbookRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseL4OrderBook` | `src/Xarchive0/Models/ApiResponseL4OrderBook.cs` |
| `GetHip3L4OrderbookError` | `src/Xarchive0/Errors/GetHip3L4OrderbookError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

