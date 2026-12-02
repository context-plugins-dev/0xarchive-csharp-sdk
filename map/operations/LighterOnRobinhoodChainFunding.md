<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOnRobinhoodChainFunding — operations

Accessor: `client.LighterOnRobinhoodChainFunding` · Source: `src/Xarchive0/Api/LighterOnRobinhoodChainFunding.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentRhLighterFunding

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentRhLighterFunding(GetCurrentRhLighterFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseFundingRate0XArchiveLighterOnRobinhoodChainFundingApi`
- **Error**: `ApiException<GetCurrentRhLighterFundingError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentRhLighterFundingRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainFunding/GetCurrentRhLighterFundingRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFundingRate0XArchiveLighterOnRobinhoodChainFundingApi` | `src/Xarchive0/Models/ApiResponseFundingRate0XArchiveLighterOnRobinhoodChainFundingApi.cs` |
| `GetCurrentRhLighterFundingError` | `src/Xarchive0/Errors/GetCurrentRhLighterFundingError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterFundingHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterFundingHistory(GetRhLighterFundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseFundingRateArray0XArchiveLighterOnRobinhoodChainFundingApi`
- **Error**: `ApiException<GetRhLighterFundingHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterFundingHistoryRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainFunding/GetRhLighterFundingHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XArchiveHyperliquidBreadthApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHyperliquidBreadthApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFundingRateArray0XArchiveLighterOnRobinhoodChainFundingApi` | `src/Xarchive0/Models/ApiResponseFundingRateArray0XArchiveLighterOnRobinhoodChainFundingApi.cs` |
| `GetRhLighterFundingHistoryError` | `src/Xarchive0/Errors/GetRhLighterFundingHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

