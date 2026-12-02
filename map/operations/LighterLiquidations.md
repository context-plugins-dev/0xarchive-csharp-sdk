<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterLiquidations — operations

Accessor: `client.LighterLiquidations` · Source: `src/Xarchive0/Api/LighterLiquidations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLighterLiquidationVolume

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterLiquidationVolume(GetLighterLiquidationVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseLiquidationVolumeArray`
- **Error**: `ApiException<GetLighterLiquidationVolumeError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterLiquidationVolumeRequest` | `src/Xarchive0/Requests/LighterLiquidations/GetLighterLiquidationVolumeRequest.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `ApiResponseLiquidationVolumeArray` | `src/Xarchive0/Models/ApiResponseLiquidationVolumeArray.cs` |
| `GetLighterLiquidationVolumeError` | `src/Xarchive0/Errors/GetLighterLiquidationVolumeError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetLighterLiquidations

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterLiquidations(GetLighterLiquidationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLighterLiquidationArray`
- **Error**: `ApiException<GetLighterLiquidationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterLiquidationsRequest` | `src/Xarchive0/Requests/LighterLiquidations/GetLighterLiquidationsRequest.cs` |
| `ApiResponseLighterLiquidationArray` | `src/Xarchive0/Models/ApiResponseLighterLiquidationArray.cs` |
| `GetLighterLiquidationsError` | `src/Xarchive0/Errors/GetLighterLiquidationsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

