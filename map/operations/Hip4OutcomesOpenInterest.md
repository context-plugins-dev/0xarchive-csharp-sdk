<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesOpenInterest — operations

Accessor: `client.Hip4OutcomesOpenInterest` · Source: `src/Xarchive0/Api/Hip4OutcomesOpenInterest.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentHip4OpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentHip4OpenInterest(GetCurrentHip4OpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseHip4OpenInterest`
- **Error**: `ApiException<GetCurrentHip4OpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentHip4OpenInterestRequest` | `src/Xarchive0/Requests/Hip4OutcomesOpenInterest/GetCurrentHip4OpenInterestRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip4OpenInterest` | `src/Xarchive0/Models/ApiResponseHip4OpenInterest.cs` |
| `GetCurrentHip4OpenInterestError` | `src/Xarchive0/Errors/GetCurrentHip4OpenInterestError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip4OpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4OpenInterest(GetHip4OpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseHip4OpenInterestArray`
- **Error**: `ApiException<GetHip4OpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4OpenInterestRequest` | `src/Xarchive0/Requests/Hip4OutcomesOpenInterest/GetHip4OpenInterestRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip4OpenInterestArray` | `src/Xarchive0/Models/ApiResponseHip4OpenInterestArray.cs` |
| `GetHip4OpenInterestError` | `src/Xarchive0/Errors/GetHip4OpenInterestError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

