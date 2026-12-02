<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterFunding — operations

Accessor: `client.LighterFunding` · Source: `src/Xarchive0/Api/LighterFunding.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentLighterFunding

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentLighterFunding(GetCurrentLighterFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseFundingRate`
- **Error**: `ApiException<GetCurrentLighterFundingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentLighterFundingRequest` | `src/Xarchive0/Requests/LighterFunding/GetCurrentLighterFundingRequest.cs` |
| `ApiResponseFundingRate` | `src/Xarchive0/Models/ApiResponseFundingRate.cs` |
| `GetCurrentLighterFundingError` | `src/Xarchive0/Errors/GetCurrentLighterFundingError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetLighterFundingHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterFundingHistory(GetLighterFundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseFundingRateArray`
- **Error**: `ApiException<GetLighterFundingHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterFundingHistoryRequest` | `src/Xarchive0/Requests/LighterFunding/GetLighterFundingHistoryRequest.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `ApiResponseFundingRateArray` | `src/Xarchive0/Models/ApiResponseFundingRateArray.cs` |
| `GetLighterFundingHistoryError` | `src/Xarchive0/Errors/GetLighterFundingHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

