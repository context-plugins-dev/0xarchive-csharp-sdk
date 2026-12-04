<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidConvenience — operations

Accessor: `client.HyperliquidConvenience` · Source: `src/Xarchive0/Api/HyperliquidConvenience.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidCvd

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidCvd(GetHyperliquidCvdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`
- **Returns**: `ApiResponseCvdBucketArray`
- **Error**: `ApiException<GetHyperliquidCvdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidCvdRequest` | `src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidCvdRequest.cs` |
| `IntervalGetHyperliquidCvd` | `src/Xarchive0/Models/Enums/IntervalGetHyperliquidCvd.cs` |
| `ApiResponseCvdBucketArray` | `src/Xarchive0/Models/ApiResponseCvdBucketArray.cs` |
| `GetHyperliquidCvdError` | `src/Xarchive0/Errors/GetHyperliquidCvdError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidFreshness

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidFreshness(GetHyperliquidFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinFreshness`
- **Error**: `ApiException<GetHyperliquidFreshnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidFreshnessRequest` | `src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidFreshnessRequest.cs` |
| `ApiResponseCoinFreshness` | `src/Xarchive0/Models/ApiResponseCoinFreshness.cs` |
| `GetHyperliquidFreshnessError` | `src/Xarchive0/Errors/GetHyperliquidFreshnessError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidLiquidationVolume

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidLiquidationVolume(GetHyperliquidLiquidationVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseLiquidationVolumeArray`
- **Error**: `ApiException<GetHyperliquidLiquidationVolumeError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidLiquidationVolumeRequest` | `src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidLiquidationVolumeRequest.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `ApiResponseLiquidationVolumeArray` | `src/Xarchive0/Models/ApiResponseLiquidationVolumeArray.cs` |
| `GetHyperliquidLiquidationVolumeError` | `src/Xarchive0/Errors/GetHyperliquidLiquidationVolumeError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidPriceHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidPriceHistory(GetHyperliquidPriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePriceSnapshotArray`
- **Error**: `ApiException<GetHyperliquidPriceHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidPriceHistoryRequest` | `src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidPriceHistoryRequest.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `ApiResponsePriceSnapshotArray` | `src/Xarchive0/Models/ApiResponsePriceSnapshotArray.cs` |
| `GetHyperliquidPriceHistoryError` | `src/Xarchive0/Errors/GetHyperliquidPriceHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidSummary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidSummary(GetHyperliquidSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinSummary`
- **Error**: `ApiException<GetHyperliquidSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidSummaryRequest` | `src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidSummaryRequest.cs` |
| `ApiResponseCoinSummary` | `src/Xarchive0/Models/ApiResponseCoinSummary.cs` |
| `GetHyperliquidSummaryError` | `src/Xarchive0/Errors/GetHyperliquidSummaryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

