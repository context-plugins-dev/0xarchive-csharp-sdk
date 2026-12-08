<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOrderBook — operations

Accessor: `client.LighterOrderBook` · Source: `src/Xarchive0/Api/LighterOrderBook.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLighterOrderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterOrderbook(GetLighterOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBook`
- **Error**: `ApiException<GetLighterOrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterOrderbookRequest` | `src/Xarchive0/Requests/LighterOrderBook/GetLighterOrderbookRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOrderBook` | `src/Xarchive0/Models/ApiResponseOrderBook.cs` |
| `GetLighterOrderbookError` | `src/Xarchive0/Errors/GetLighterOrderbookError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterOrderbookHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterOrderbookHistory(GetLighterOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `cursor_seq` ← `CursorSeq`, `limit` ← `Limit`, `depth` ← `Depth`, `granularity` ← `Granularity`
- **Returns**: `ApiResponseOrderBookArray`
- **Error**: `ApiException<GetLighterOrderbookHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterOrderbookHistoryRequest` | `src/Xarchive0/Requests/LighterOrderBook/GetLighterOrderbookHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Granularity0XarchiveLighterOnRobinhoodChainOrderBookApi` | `src/Xarchive0/Models/Enums/Granularity0XarchiveLighterOnRobinhoodChainOrderBookApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOrderBookArray` | `src/Xarchive0/Models/ApiResponseOrderBookArray.cs` |
| `GetLighterOrderbookHistoryError` | `src/Xarchive0/Errors/GetLighterOrderbookHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

