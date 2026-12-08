<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidLiquidations — operations

Accessor: `client.HyperliquidLiquidations` · Source: `src/Xarchive0/Api/HyperliquidLiquidations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidLiquidationLevels

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidLiquidationLevels(GetHyperliquidLiquidationLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`, `at` ← `At`
- **Returns**: `ApiResponseLiquidationLevels`
- **Error**: `ApiException<GetHyperliquidLiquidationLevelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidLiquidationLevelsRequest` | `src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationLevelsRequest.cs` |
| `Side0XarchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3LiquidationsApi.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLiquidationLevels` | `src/Xarchive0/Models/ApiResponseLiquidationLevels.cs` |
| `GetHyperliquidLiquidationLevelsError` | `src/Xarchive0/Errors/GetHyperliquidLiquidationLevelsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidLiquidationLevelsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidLiquidationLevelsHistory(GetHyperliquidLiquidationLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `summary` ← `Summary`, `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`
- **Returns**: `ApiResponseLiquidationLevelsHistory`
- **Error**: `ApiException<GetHyperliquidLiquidationLevelsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidLiquidationLevelsHistoryRequest` | `src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationLevelsHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Side0XarchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3LiquidationsApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLiquidationLevelsHistory` | `src/Xarchive0/Models/ApiResponseLiquidationLevelsHistory.cs` |
| `GetHyperliquidLiquidationLevelsHistoryError` | `src/Xarchive0/Errors/GetHyperliquidLiquidationLevelsHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidLiquidations

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidLiquidations(GetHyperliquidLiquidationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLiquidationArray`
- **Error**: `ApiException<GetHyperliquidLiquidationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidLiquidationsRequest` | `src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLiquidationArray` | `src/Xarchive0/Models/ApiResponseLiquidationArray.cs` |
| `GetHyperliquidLiquidationsError` | `src/Xarchive0/Errors/GetHyperliquidLiquidationsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidLiquidationsByUser

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidLiquidationsByUser(GetHyperliquidLiquidationsByUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `User`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `coin` ← `Coin`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLiquidationArray`
- **Error**: `ApiException<GetHyperliquidLiquidationsByUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidLiquidationsByUserRequest` | `src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationsByUserRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLiquidationArray` | `src/Xarchive0/Models/ApiResponseLiquidationArray.cs` |
| `GetHyperliquidLiquidationsByUserError` | `src/Xarchive0/Errors/GetHyperliquidLiquidationsByUserError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

