<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterConvenience — operations

Accessor: `client.LighterConvenience` · Source: `src/Xarchive0/Api/LighterConvenience.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLighterFreshness

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterFreshness(GetLighterFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinFreshness`
- **Error**: `ApiException<GetLighterFreshnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterFreshnessRequest` | `src/Xarchive0/Requests/LighterConvenience/GetLighterFreshnessRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseCoinFreshness` | `src/Xarchive0/Models/ApiResponseCoinFreshness.cs` |
| `GetLighterFreshnessError` | `src/Xarchive0/Errors/GetLighterFreshnessError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterPriceHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterPriceHistory(GetLighterPriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePriceSnapshotArray`
- **Error**: `ApiException<GetLighterPriceHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterPriceHistoryRequest` | `src/Xarchive0/Requests/LighterConvenience/GetLighterPriceHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePriceSnapshotArray` | `src/Xarchive0/Models/ApiResponsePriceSnapshotArray.cs` |
| `GetLighterPriceHistoryError` | `src/Xarchive0/Errors/GetLighterPriceHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterSummary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterSummary(GetLighterSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinSummary`
- **Error**: `ApiException<GetLighterSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterSummaryRequest` | `src/Xarchive0/Requests/LighterConvenience/GetLighterSummaryRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseCoinSummary` | `src/Xarchive0/Models/ApiResponseCoinSummary.cs` |
| `GetLighterSummaryError` | `src/Xarchive0/Errors/GetLighterSummaryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

