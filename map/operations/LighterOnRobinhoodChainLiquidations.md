<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOnRobinhoodChainLiquidations — operations

Accessor: `client.LighterOnRobinhoodChainLiquidations` · Source: `src/Xarchive0/Api/LighterOnRobinhoodChainLiquidations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRhLighterLiquidationVolume

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterLiquidationVolume(GetRhLighterLiquidationVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseLighterLiquidationVolumeArray`
- **Error**: `ApiException<GetRhLighterLiquidationVolumeError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterLiquidationVolumeRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainLiquidations/GetRhLighterLiquidationVolumeRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XArchiveHyperliquidBreadthApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHyperliquidBreadthApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterLiquidationVolumeArray` | `src/Xarchive0/Models/ApiResponseLighterLiquidationVolumeArray.cs` |
| `GetRhLighterLiquidationVolumeError` | `src/Xarchive0/Errors/GetRhLighterLiquidationVolumeError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterLiquidations

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterLiquidations(GetRhLighterLiquidationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLighterLiquidationArray0XArchiveLighterOnRobinhoodChainLiquidationsApi`
- **Error**: `ApiException<GetRhLighterLiquidationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterLiquidationsRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainLiquidations/GetRhLighterLiquidationsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterLiquidationArray0XArchiveLighterOnRobinhoodChainLiquidationsApi` | `src/Xarchive0/Models/ApiResponseLighterLiquidationArray0XArchiveLighterOnRobinhoodChainLiquidationsApi.cs` |
| `GetRhLighterLiquidationsError` | `src/Xarchive0/Errors/GetRhLighterLiquidationsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

