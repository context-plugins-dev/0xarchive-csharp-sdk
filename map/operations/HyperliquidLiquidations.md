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
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidLiquidationLevelsRequest` | `src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationLevelsRequest.cs` |
| `Side0XArchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XArchiveHip3LiquidationsApi.cs` |
| `ApiResponseLiquidationLevels` | `src/Xarchive0/Models/ApiResponseLiquidationLevels.cs` |
| `GetHyperliquidLiquidationLevelsError` | `src/Xarchive0/Errors/GetHyperliquidLiquidationLevelsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidLiquidationLevelsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidLiquidationLevelsHistory(GetHyperliquidLiquidationLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `summary` ← `Summary`, `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`
- **Returns**: `ApiResponseLiquidationLevelsHistory`
- **Error**: `ApiException<GetHyperliquidLiquidationLevelsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidLiquidationLevelsHistoryRequest` | `src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationLevelsHistoryRequest.cs` |
| `Side0XArchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XArchiveHip3LiquidationsApi.cs` |
| `ApiResponseLiquidationLevelsHistory` | `src/Xarchive0/Models/ApiResponseLiquidationLevelsHistory.cs` |
| `GetHyperliquidLiquidationLevelsHistoryError` | `src/Xarchive0/Errors/GetHyperliquidLiquidationLevelsHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidLiquidations

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidLiquidations(GetHyperliquidLiquidationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLiquidationArray0XArchiveHyperliquidLiquidationsApi`
- **Error**: `ApiException<GetHyperliquidLiquidationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidLiquidationsRequest` | `src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationsRequest.cs` |
| `ApiResponseLiquidationArray0XArchiveHyperliquidLiquidationsApi` | `src/Xarchive0/Models/ApiResponseLiquidationArray0XArchiveHyperliquidLiquidationsApi.cs` |
| `GetHyperliquidLiquidationsError` | `src/Xarchive0/Errors/GetHyperliquidLiquidationsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidLiquidationsByUser

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidLiquidationsByUser(GetHyperliquidLiquidationsByUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `User`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLiquidationArray0XArchiveHyperliquidLiquidationsApi`
- **Error**: `ApiException<GetHyperliquidLiquidationsByUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidLiquidationsByUserRequest` | `src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationsByUserRequest.cs` |
| `ApiResponseLiquidationArray0XArchiveHyperliquidLiquidationsApi` | `src/Xarchive0/Models/ApiResponseLiquidationArray0XArchiveHyperliquidLiquidationsApi.cs` |
| `GetHyperliquidLiquidationsByUserError` | `src/Xarchive0/Errors/GetHyperliquidLiquidationsByUserError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

