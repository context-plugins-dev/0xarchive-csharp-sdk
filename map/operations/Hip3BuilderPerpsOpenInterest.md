<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsOpenInterest — operations

Accessor: `client.Hip3BuilderPerpsOpenInterest` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsOpenInterest.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentHip3OpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentHip3OpenInterest(GetCurrentHip3OpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseOpenInterest`
- **Error**: `ApiException<GetCurrentHip3OpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentHip3OpenInterestRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOpenInterest/GetCurrentHip3OpenInterestRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOpenInterest` | `src/Xarchive0/Models/ApiResponseOpenInterest.cs` |
| `GetCurrentHip3OpenInterestError` | `src/Xarchive0/Errors/GetCurrentHip3OpenInterestError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3OpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3OpenInterest(GetHip3OpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseOpenInterestArray`
- **Error**: `ApiException<GetHip3OpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3OpenInterestRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOpenInterest/GetHip3OpenInterestRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOpenInterestArray` | `src/Xarchive0/Models/ApiResponseOpenInterestArray.cs` |
| `GetHip3OpenInterestError` | `src/Xarchive0/Errors/GetHip3OpenInterestError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

