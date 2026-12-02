<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidBreadth — operations

Accessor: `client.HyperliquidBreadth` · Source: `src/Xarchive0/Api/HyperliquidBreadth.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetBreadthAboveVwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetBreadthAboveVwap(GetBreadthAboveVwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseBreadthSnapshotArray0XArchiveHyperliquidBreadthApi`
- **Error**: `ApiException<GetBreadthAboveVwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBreadthAboveVwapRequest` | `src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveVwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XArchiveHyperliquidBreadthApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHyperliquidBreadthApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseBreadthSnapshotArray0XArchiveHyperliquidBreadthApi` | `src/Xarchive0/Models/ApiResponseBreadthSnapshotArray0XArchiveHyperliquidBreadthApi.cs` |
| `GetBreadthAboveVwapError` | `src/Xarchive0/Errors/GetBreadthAboveVwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetBreadthAboveVwapCurrent

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetBreadthAboveVwapCurrent(GetBreadthAboveVwapCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseBreadthSnapshot0XArchiveHyperliquidBreadthApi`
- **Error**: `ApiException<GetBreadthAboveVwapCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBreadthAboveVwapCurrentRequest` | `src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveVwapCurrentRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseBreadthSnapshot0XArchiveHyperliquidBreadthApi` | `src/Xarchive0/Models/ApiResponseBreadthSnapshot0XArchiveHyperliquidBreadthApi.cs` |
| `GetBreadthAboveVwapCurrentError` | `src/Xarchive0/Errors/GetBreadthAboveVwapCurrentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

