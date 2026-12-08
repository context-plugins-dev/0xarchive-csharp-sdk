<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsBreadth — operations

Accessor: `client.Hip3BuilderPerpsBreadth` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsBreadth.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3BreadthAboveMa

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3BreadthAboveMa(GetHip3BreadthAboveMaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `N`
- **Query params (wire ← C#)**: `n` ← `N`, `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseMaBreadthReadingArray`
- **Error**: `ApiException<GetHip3BreadthAboveMaError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3BreadthAboveMaRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsBreadth/GetHip3BreadthAboveMaRequest.cs` |
| `NVariantBhuskm` | `src/Xarchive0/Models/Enums/NVariantBhuskm.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMaBreadthReadingArray` | `src/Xarchive0/Models/ApiResponseMaBreadthReadingArray.cs` |
| `GetHip3BreadthAboveMaError` | `src/Xarchive0/Errors/GetHip3BreadthAboveMaError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3BreadthAboveMaCurrent

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3BreadthAboveMaCurrent(GetHip3BreadthAboveMaCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `N`
- **Query params (wire ← C#)**: `n` ← `N`
- **Returns**: `ApiResponseMaBreadthReading`
- **Error**: `ApiException<GetHip3BreadthAboveMaCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3BreadthAboveMaCurrentRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsBreadth/GetHip3BreadthAboveMaCurrentRequest.cs` |
| `NVariantBhuskm` | `src/Xarchive0/Models/Enums/NVariantBhuskm.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMaBreadthReading` | `src/Xarchive0/Models/ApiResponseMaBreadthReading.cs` |
| `GetHip3BreadthAboveMaCurrentError` | `src/Xarchive0/Errors/GetHip3BreadthAboveMaCurrentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3BreadthAboveVwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3BreadthAboveVwap(GetHip3BreadthAboveVwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseBreadthSnapshotArray`
- **Error**: `ApiException<GetHip3BreadthAboveVwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3BreadthAboveVwapRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsBreadth/GetHip3BreadthAboveVwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseBreadthSnapshotArray` | `src/Xarchive0/Models/ApiResponseBreadthSnapshotArray.cs` |
| `GetHip3BreadthAboveVwapError` | `src/Xarchive0/Errors/GetHip3BreadthAboveVwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3BreadthAboveVwapCurrent

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3BreadthAboveVwapCurrent(GetHip3BreadthAboveVwapCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseBreadthSnapshot`
- **Error**: `ApiException<GetHip3BreadthAboveVwapCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3BreadthAboveVwapCurrentRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsBreadth/GetHip3BreadthAboveVwapCurrentRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseBreadthSnapshot` | `src/Xarchive0/Models/ApiResponseBreadthSnapshot.cs` |
| `GetHip3BreadthAboveVwapCurrentError` | `src/Xarchive0/Errors/GetHip3BreadthAboveVwapCurrentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

