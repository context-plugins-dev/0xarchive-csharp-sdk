<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsConvenience — operations

Accessor: `client.Hip3BuilderPerpsConvenience` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsConvenience.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3Cvd

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Cvd(GetHip3CvdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`
- **Returns**: `ApiResponseCvdBucketArray`
- **Error**: `ApiException<GetHip3CvdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3CvdRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsConvenience/GetHip3CvdRequest.cs` |
| `IntervalGetHip3Cvd` | `src/Xarchive0/Models/Enums/IntervalGetHip3Cvd.cs` |
| `ApiResponseCvdBucketArray` | `src/Xarchive0/Models/ApiResponseCvdBucketArray.cs` |
| `GetHip3CvdError` | `src/Xarchive0/Errors/GetHip3CvdError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip3Freshness

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Freshness(GetHip3FreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinFreshness`
- **Error**: `ApiException<GetHip3FreshnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3FreshnessRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsConvenience/GetHip3FreshnessRequest.cs` |
| `ApiResponseCoinFreshness` | `src/Xarchive0/Models/ApiResponseCoinFreshness.cs` |
| `GetHip3FreshnessError` | `src/Xarchive0/Errors/GetHip3FreshnessError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip3PriceHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3PriceHistory(GetHip3PriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePriceSnapshotArray`
- **Error**: `ApiException<GetHip3PriceHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3PriceHistoryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsConvenience/GetHip3PriceHistoryRequest.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `ApiResponsePriceSnapshotArray` | `src/Xarchive0/Models/ApiResponsePriceSnapshotArray.cs` |
| `GetHip3PriceHistoryError` | `src/Xarchive0/Errors/GetHip3PriceHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip3Summary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Summary(GetHip3SummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinSummary`
- **Error**: `ApiException<GetHip3SummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3SummaryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsConvenience/GetHip3SummaryRequest.cs` |
| `ApiResponseCoinSummary` | `src/Xarchive0/Models/ApiResponseCoinSummary.cs` |
| `GetHip3SummaryError` | `src/Xarchive0/Errors/GetHip3SummaryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

