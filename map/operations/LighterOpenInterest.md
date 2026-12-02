<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOpenInterest — operations

Accessor: `client.LighterOpenInterest` · Source: `src/Xarchive0/Api/LighterOpenInterest.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentLighterOpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentLighterOpenInterest(GetCurrentLighterOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseOpenInterest`
- **Error**: `ApiException<GetCurrentLighterOpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentLighterOpenInterestRequest` | `src/Xarchive0/Requests/LighterOpenInterest/GetCurrentLighterOpenInterestRequest.cs` |
| `ApiResponseOpenInterest` | `src/Xarchive0/Models/ApiResponseOpenInterest.cs` |
| `GetCurrentLighterOpenInterestError` | `src/Xarchive0/Errors/GetCurrentLighterOpenInterestError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetLighterOpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterOpenInterest(GetLighterOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseOpenInterestArray`
- **Error**: `ApiException<GetLighterOpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterOpenInterestRequest` | `src/Xarchive0/Requests/LighterOpenInterest/GetLighterOpenInterestRequest.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `ApiResponseOpenInterestArray` | `src/Xarchive0/Models/ApiResponseOpenInterestArray.cs` |
| `GetLighterOpenInterestError` | `src/Xarchive0/Errors/GetLighterOpenInterestError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

