<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsFullDepthL2OrderBook — operations

Accessor: `client.Hip3BuilderPerpsFullDepthL2OrderBook` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsFullDepthL2OrderBook.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3FullDepthL2Diffs

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3FullDepthL2Diffs(GetHip3FullDepthL2DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseL2OrderBookDiffArray`
- **Error**: `ApiException<GetHip3FullDepthL2DiffsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3FullDepthL2DiffsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsFullDepthL2OrderBook/GetHip3FullDepthL2DiffsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseL2OrderBookDiffArray` | `src/Xarchive0/Models/ApiResponseL2OrderBookDiffArray.cs` |
| `GetHip3FullDepthL2DiffsError` | `src/Xarchive0/Errors/GetHip3FullDepthL2DiffsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3FullDepthL2History

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3FullDepthL2History(GetHip3FullDepthL2HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `depth` ← `Depth`
- **Returns**: `ApiResponseFullDepthL2OrderBookArray`
- **Error**: `ApiException<GetHip3FullDepthL2HistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3FullDepthL2HistoryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsFullDepthL2OrderBook/GetHip3FullDepthL2HistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFullDepthL2OrderBookArray` | `src/Xarchive0/Models/ApiResponseFullDepthL2OrderBookArray.cs` |
| `GetHip3FullDepthL2HistoryError` | `src/Xarchive0/Errors/GetHip3FullDepthL2HistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3FullDepthL2Orderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3FullDepthL2Orderbook(GetHip3FullDepthL2OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseFullDepthL2OrderBook`
- **Error**: `ApiException<GetHip3FullDepthL2OrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3FullDepthL2OrderbookRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsFullDepthL2OrderBook/GetHip3FullDepthL2OrderbookRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFullDepthL2OrderBook` | `src/Xarchive0/Models/ApiResponseFullDepthL2OrderBook.cs` |
| `GetHip3FullDepthL2OrderbookError` | `src/Xarchive0/Errors/GetHip3FullDepthL2OrderbookError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

