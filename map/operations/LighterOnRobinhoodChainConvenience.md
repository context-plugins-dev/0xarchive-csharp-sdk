<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOnRobinhoodChainConvenience — operations

Accessor: `client.LighterOnRobinhoodChainConvenience` · Source: `src/Xarchive0/Api/LighterOnRobinhoodChainConvenience.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRhLighterFreshness

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterFreshness(GetRhLighterFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinFreshness0XArchiveLighterOnRobinhoodChainConvenienceApi`
- **Error**: `ApiException<GetRhLighterFreshnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterFreshnessRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainConvenience/GetRhLighterFreshnessRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseCoinFreshness0XArchiveLighterOnRobinhoodChainConvenienceApi` | `src/Xarchive0/Models/ApiResponseCoinFreshness0XArchiveLighterOnRobinhoodChainConvenienceApi.cs` |
| `GetRhLighterFreshnessError` | `src/Xarchive0/Errors/GetRhLighterFreshnessError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterPriceHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterPriceHistory(GetRhLighterPriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePriceSnapshotArray0XArchiveLighterOnRobinhoodChainConvenienceApi`
- **Error**: `ApiException<GetRhLighterPriceHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterPriceHistoryRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainConvenience/GetRhLighterPriceHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XArchiveHyperliquidBreadthApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHyperliquidBreadthApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePriceSnapshotArray0XArchiveLighterOnRobinhoodChainConvenienceApi` | `src/Xarchive0/Models/ApiResponsePriceSnapshotArray0XArchiveLighterOnRobinhoodChainConvenienceApi.cs` |
| `GetRhLighterPriceHistoryError` | `src/Xarchive0/Errors/GetRhLighterPriceHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterSummary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterSummary(GetRhLighterSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseCoinSummary0XArchiveLighterOnRobinhoodChainConvenienceApi`
- **Error**: `ApiException<GetRhLighterSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterSummaryRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainConvenience/GetRhLighterSummaryRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseCoinSummary0XArchiveLighterOnRobinhoodChainConvenienceApi` | `src/Xarchive0/Models/ApiResponseCoinSummary0XArchiveLighterOnRobinhoodChainConvenienceApi.cs` |
| `GetRhLighterSummaryError` | `src/Xarchive0/Errors/GetRhLighterSummaryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

