<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOnRobinhoodChainOrderBook — operations

Accessor: `client.LighterOnRobinhoodChainOrderBook` · Source: `src/Xarchive0/Api/LighterOnRobinhoodChainOrderBook.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRhLighterOrderbook

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterOrderbook(GetRhLighterOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `depth` ← `Depth`
- **Returns**: `ApiResponseOrderBook0XArchiveLighterOnRobinhoodChainOrderBookApi`
- **Error**: `ApiException<GetRhLighterOrderbookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterOrderbookRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainOrderBook/GetRhLighterOrderbookRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOrderBook0XArchiveLighterOnRobinhoodChainOrderBookApi` | `src/Xarchive0/Models/ApiResponseOrderBook0XArchiveLighterOnRobinhoodChainOrderBookApi.cs` |
| `GetRhLighterOrderbookError` | `src/Xarchive0/Errors/GetRhLighterOrderbookError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterOrderbookHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterOrderbookHistory(GetRhLighterOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `cursor_seq` ← `CursorSeq`, `limit` ← `Limit`, `depth` ← `Depth`, `granularity` ← `Granularity`
- **Returns**: `ApiResponseOrderBookArray0XArchiveLighterOnRobinhoodChainOrderBookApi`
- **Error**: `ApiException<GetRhLighterOrderbookHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterOrderbookHistoryRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainOrderBook/GetRhLighterOrderbookHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Granularity0XArchiveLighterL3OrderBookApi` | `src/Xarchive0/Models/Enums/Granularity0XArchiveLighterL3OrderBookApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOrderBookArray0XArchiveLighterOnRobinhoodChainOrderBookApi` | `src/Xarchive0/Models/ApiResponseOrderBookArray0XArchiveLighterOnRobinhoodChainOrderBookApi.cs` |
| `GetRhLighterOrderbookHistoryError` | `src/Xarchive0/Errors/GetRhLighterOrderbookHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

