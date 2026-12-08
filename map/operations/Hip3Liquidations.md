<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3Liquidations — operations

Accessor: `client.Hip3Liquidations` · Source: `src/Xarchive0/Api/Hip3Liquidations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3LiquidationLevels

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3LiquidationLevels(GetHip3LiquidationLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`, `at` ← `At`
- **Returns**: `ApiResponseLiquidationLevels`
- **Error**: `ApiException<GetHip3LiquidationLevelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3LiquidationLevelsRequest` | `src/Xarchive0/Requests/Hip3Liquidations/GetHip3LiquidationLevelsRequest.cs` |
| `Side0XarchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3LiquidationsApi.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLiquidationLevels` | `src/Xarchive0/Models/ApiResponseLiquidationLevels.cs` |
| `GetHip3LiquidationLevelsError` | `src/Xarchive0/Errors/GetHip3LiquidationLevelsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3LiquidationLevelsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3LiquidationLevelsHistory(GetHip3LiquidationLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `summary` ← `Summary`, `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`
- **Returns**: `ApiResponseLiquidationLevelsHistory`
- **Error**: `ApiException<GetHip3LiquidationLevelsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3LiquidationLevelsHistoryRequest` | `src/Xarchive0/Requests/Hip3Liquidations/GetHip3LiquidationLevelsHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Side0XarchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3LiquidationsApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLiquidationLevelsHistory` | `src/Xarchive0/Models/ApiResponseLiquidationLevelsHistory.cs` |
| `GetHip3LiquidationLevelsHistoryError` | `src/Xarchive0/Errors/GetHip3LiquidationLevelsHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

