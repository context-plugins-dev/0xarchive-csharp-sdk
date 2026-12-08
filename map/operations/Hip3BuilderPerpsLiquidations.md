<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsLiquidations — operations

Accessor: `client.Hip3BuilderPerpsLiquidations` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsLiquidations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3LiquidationVolume

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3LiquidationVolume(GetHip3LiquidationVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseLiquidationVolumeArray`
- **Error**: `ApiException<GetHip3LiquidationVolumeError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3LiquidationVolumeRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsLiquidations/GetHip3LiquidationVolumeRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLiquidationVolumeArray` | `src/Xarchive0/Models/ApiResponseLiquidationVolumeArray.cs` |
| `GetHip3LiquidationVolumeError` | `src/Xarchive0/Errors/GetHip3LiquidationVolumeError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3Liquidations

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Liquidations(GetHip3LiquidationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLiquidationArray`
- **Error**: `ApiException<GetHip3LiquidationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3LiquidationsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsLiquidations/GetHip3LiquidationsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLiquidationArray` | `src/Xarchive0/Models/ApiResponseLiquidationArray.cs` |
| `GetHip3LiquidationsError` | `src/Xarchive0/Errors/GetHip3LiquidationsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

