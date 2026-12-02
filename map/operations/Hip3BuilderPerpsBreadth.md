<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsBreadth — operations

Accessor: `client.Hip3BuilderPerpsBreadth` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsBreadth.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3BreadthAboveVwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3BreadthAboveVwap(GetHip3BreadthAboveVwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseBreadthSnapshotArray`
- **Error**: `ApiException<GetHip3BreadthAboveVwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3BreadthAboveVwapRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsBreadth/GetHip3BreadthAboveVwapRequest.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `ApiResponseBreadthSnapshotArray` | `src/Xarchive0/Models/ApiResponseBreadthSnapshotArray.cs` |
| `GetHip3BreadthAboveVwapError` | `src/Xarchive0/Errors/GetHip3BreadthAboveVwapError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip3BreadthAboveVwapCurrent

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3BreadthAboveVwapCurrent(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseBreadthSnapshot`
- **Error**: `ApiException<GetHip3BreadthAboveVwapCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiResponseBreadthSnapshot` | `src/Xarchive0/Models/ApiResponseBreadthSnapshot.cs` |
| `GetHip3BreadthAboveVwapCurrentError` | `src/Xarchive0/Errors/GetHip3BreadthAboveVwapCurrentError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

