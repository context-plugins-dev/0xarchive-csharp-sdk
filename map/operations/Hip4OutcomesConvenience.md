<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesConvenience — operations

Accessor: `client.Hip4OutcomesConvenience` · Source: `src/Xarchive0/Api/Hip4OutcomesConvenience.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4Freshness

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Freshness(GetHip4FreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinFreshness`
- **Error**: `ApiException<GetHip4FreshnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4FreshnessRequest` | `src/Xarchive0/Requests/Hip4OutcomesConvenience/GetHip4FreshnessRequest.cs` |
| `ApiResponseCoinFreshness` | `src/Xarchive0/Models/ApiResponseCoinFreshness.cs` |
| `GetHip4FreshnessError` | `src/Xarchive0/Errors/GetHip4FreshnessError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4PriceHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4PriceHistory(GetHip4PriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePriceSnapshotArray`
- **Error**: `ApiException<GetHip4PriceHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4PriceHistoryRequest` | `src/Xarchive0/Requests/Hip4OutcomesConvenience/GetHip4PriceHistoryRequest.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `ApiResponsePriceSnapshotArray` | `src/Xarchive0/Models/ApiResponsePriceSnapshotArray.cs` |
| `GetHip4PriceHistoryError` | `src/Xarchive0/Errors/GetHip4PriceHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4Summary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Summary(GetHip4SummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinSummary`
- **Error**: `ApiException<GetHip4SummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4SummaryRequest` | `src/Xarchive0/Requests/Hip4OutcomesConvenience/GetHip4SummaryRequest.cs` |
| `ApiResponseCoinSummary` | `src/Xarchive0/Models/ApiResponseCoinSummary.cs` |
| `GetHip4SummaryError` | `src/Xarchive0/Errors/GetHip4SummaryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

