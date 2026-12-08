<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidFunding — operations

Accessor: `client.HyperliquidFunding` · Source: `src/Xarchive0/Api/HyperliquidFunding.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentHyperliquidFunding

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentHyperliquidFunding(GetCurrentHyperliquidFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseFundingRate`
- **Error**: `ApiException<GetCurrentHyperliquidFundingError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentHyperliquidFundingRequest` | `src/Xarchive0/Requests/HyperliquidFunding/GetCurrentHyperliquidFundingRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFundingRate` | `src/Xarchive0/Models/ApiResponseFundingRate.cs` |
| `GetCurrentHyperliquidFundingError` | `src/Xarchive0/Errors/GetCurrentHyperliquidFundingError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidFundingHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidFundingHistory(GetHyperliquidFundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseFundingRateArray`
- **Error**: `ApiException<GetHyperliquidFundingHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidFundingHistoryRequest` | `src/Xarchive0/Requests/HyperliquidFunding/GetHyperliquidFundingHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFundingRateArray` | `src/Xarchive0/Models/ApiResponseFundingRateArray.cs` |
| `GetHyperliquidFundingHistoryError` | `src/Xarchive0/Errors/GetHyperliquidFundingHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

