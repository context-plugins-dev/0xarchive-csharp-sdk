<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidBreadth — operations

Accessor: `client.HyperliquidBreadth` · Source: `src/Xarchive0/Api/HyperliquidBreadth.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetBreadthAboveMa

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetBreadthAboveMa(GetBreadthAboveMaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `N`
- **Query params (wire ← C#)**: `n` ← `N`, `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseMaBreadthReadingArray`
- **Error**: `ApiException<GetBreadthAboveMaError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBreadthAboveMaRequest` | `src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveMaRequest.cs` |
| `NVariantBhuskm` | `src/Xarchive0/Models/Enums/NVariantBhuskm.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMaBreadthReadingArray` | `src/Xarchive0/Models/ApiResponseMaBreadthReadingArray.cs` |
| `GetBreadthAboveMaError` | `src/Xarchive0/Errors/GetBreadthAboveMaError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetBreadthAboveMaCurrent

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetBreadthAboveMaCurrent(GetBreadthAboveMaCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `N`
- **Query params (wire ← C#)**: `n` ← `N`
- **Returns**: `ApiResponseMaBreadthReading`
- **Error**: `ApiException<GetBreadthAboveMaCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBreadthAboveMaCurrentRequest` | `src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveMaCurrentRequest.cs` |
| `NVariantBhuskm` | `src/Xarchive0/Models/Enums/NVariantBhuskm.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMaBreadthReading` | `src/Xarchive0/Models/ApiResponseMaBreadthReading.cs` |
| `GetBreadthAboveMaCurrentError` | `src/Xarchive0/Errors/GetBreadthAboveMaCurrentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetBreadthAboveVwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetBreadthAboveVwap(GetBreadthAboveVwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseBreadthSnapshotArray`
- **Error**: `ApiException<GetBreadthAboveVwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBreadthAboveVwapRequest` | `src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveVwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseBreadthSnapshotArray` | `src/Xarchive0/Models/ApiResponseBreadthSnapshotArray.cs` |
| `GetBreadthAboveVwapError` | `src/Xarchive0/Errors/GetBreadthAboveVwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetBreadthAboveVwapCurrent

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetBreadthAboveVwapCurrent(GetBreadthAboveVwapCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseBreadthSnapshot`
- **Error**: `ApiException<GetBreadthAboveVwapCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBreadthAboveVwapCurrentRequest` | `src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveVwapCurrentRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseBreadthSnapshot` | `src/Xarchive0/Models/ApiResponseBreadthSnapshot.cs` |
| `GetBreadthAboveVwapCurrentError` | `src/Xarchive0/Errors/GetBreadthAboveVwapCurrentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

