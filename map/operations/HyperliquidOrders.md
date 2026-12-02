<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidOrders — operations

Accessor: `client.HyperliquidOrders` · Source: `src/Xarchive0/Api/HyperliquidOrders.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidOrderFlow

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidOrderFlow(GetHyperliquidOrderFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `granularity` ← `Granularity`
- **Returns**: `V1HyperliquidOrdersFlowResponse`
- **Error**: `ApiException<GetHyperliquidOrderFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidOrderFlowRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidOrderFlowRequest.cs` |
| `Granularity` | `src/Xarchive0/Models/Enums/Granularity.cs` |
| `V1HyperliquidOrdersFlowResponse` | `src/Xarchive0/Models/V1HyperliquidOrdersFlowResponse.cs` |
| `GetHyperliquidOrderFlowError` | `src/Xarchive0/Errors/GetHyperliquidOrderFlowError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidOrderHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidOrderHistory(GetHyperliquidOrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `status` ← `Status`, `order_type` ← `OrderType`, `triggered` ← `Triggered`, `user` ← `User`
- **Returns**: `V1HyperliquidOrdersHistoryResponse`
- **Error**: `ApiException<GetHyperliquidOrderHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidOrderHistoryRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidOrderHistoryRequest.cs` |
| `Status0XArchiveHip3BuilderPerpsOrdersApi` | `src/Xarchive0/Models/Enums/Status0XArchiveHip3BuilderPerpsOrdersApi.cs` |
| `OrderType` | `src/Xarchive0/Models/Enums/OrderType.cs` |
| `V1HyperliquidOrdersHistoryResponse` | `src/Xarchive0/Models/V1HyperliquidOrdersHistoryResponse.cs` |
| `GetHyperliquidOrderHistoryError` | `src/Xarchive0/Errors/GetHyperliquidOrderHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidTpsl

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidTpsl(GetHyperliquidTpslRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `user` ← `User`
- **Returns**: `V1HyperliquidOrdersTpslResponse`
- **Error**: `ApiException<GetHyperliquidTpslError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidTpslRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTpslRequest.cs` |
| `V1HyperliquidOrdersTpslResponse` | `src/Xarchive0/Models/V1HyperliquidOrdersTpslResponse.cs` |
| `GetHyperliquidTpslError` | `src/Xarchive0/Errors/GetHyperliquidTpslError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidTriggerLevels

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidTriggerLevels(GetHyperliquidTriggerLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`
- **Returns**: `ApiResponseTriggerLevels`
- **Error**: `ApiException<GetHyperliquidTriggerLevelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidTriggerLevelsRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTriggerLevelsRequest.cs` |
| `Side0XArchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XArchiveHip3LiquidationsApi.cs` |
| `ApiResponseTriggerLevels` | `src/Xarchive0/Models/ApiResponseTriggerLevels.cs` |
| `GetHyperliquidTriggerLevelsError` | `src/Xarchive0/Errors/GetHyperliquidTriggerLevelsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHyperliquidTriggerLevelsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidTriggerLevelsHistory(GetHyperliquidTriggerLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `summary` ← `Summary`, `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`
- **Returns**: `ApiResponseTriggerLevelsHistory`
- **Error**: `ApiException<GetHyperliquidTriggerLevelsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidTriggerLevelsHistoryRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTriggerLevelsHistoryRequest.cs` |
| `Side0XArchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XArchiveHip3LiquidationsApi.cs` |
| `ApiResponseTriggerLevelsHistory` | `src/Xarchive0/Models/ApiResponseTriggerLevelsHistory.cs` |
| `GetHyperliquidTriggerLevelsHistoryError` | `src/Xarchive0/Errors/GetHyperliquidTriggerLevelsHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

