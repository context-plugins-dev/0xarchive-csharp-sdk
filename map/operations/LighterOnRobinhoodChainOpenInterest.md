<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOnRobinhoodChainOpenInterest — operations

Accessor: `client.LighterOnRobinhoodChainOpenInterest` · Source: `src/Xarchive0/Api/LighterOnRobinhoodChainOpenInterest.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentRhLighterOpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentRhLighterOpenInterest(GetCurrentRhLighterOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseOpenInterest0XArchiveLighterOnRobinhoodChainOpenInterestApi`
- **Error**: `ApiException<GetCurrentRhLighterOpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentRhLighterOpenInterestRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainOpenInterest/GetCurrentRhLighterOpenInterestRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOpenInterest0XArchiveLighterOnRobinhoodChainOpenInterestApi` | `src/Xarchive0/Models/ApiResponseOpenInterest0XArchiveLighterOnRobinhoodChainOpenInterestApi.cs` |
| `GetCurrentRhLighterOpenInterestError` | `src/Xarchive0/Errors/GetCurrentRhLighterOpenInterestError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterOpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterOpenInterest(GetRhLighterOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseOpenInterestArray0XArchiveLighterOnRobinhoodChainOpenInterestApi`
- **Error**: `ApiException<GetRhLighterOpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterOpenInterestRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainOpenInterest/GetRhLighterOpenInterestRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XArchiveHyperliquidBreadthApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHyperliquidBreadthApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOpenInterestArray0XArchiveLighterOnRobinhoodChainOpenInterestApi` | `src/Xarchive0/Models/ApiResponseOpenInterestArray0XArchiveLighterOnRobinhoodChainOpenInterestApi.cs` |
| `GetRhLighterOpenInterestError` | `src/Xarchive0/Errors/GetRhLighterOpenInterestError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

