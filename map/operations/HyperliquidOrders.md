<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidOrders — operations

Accessor: `client.HyperliquidOrders` · Source: `src/Xarchive0/Api/HyperliquidOrders.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidOrderFlow

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidOrderFlow(GetHyperliquidOrderFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`, `granularity` ← `Granularity`
- **Returns**: `V1HyperliquidOrdersFlowResponse`
- **Error**: `ApiException<GetHyperliquidOrderFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidOrderFlowRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidOrderFlowRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XarchiveHip3BuilderPerpsOrdersApi` | `src/Xarchive0/Models/Enums/Interval0XarchiveHip3BuilderPerpsOrdersApi.cs` |
| `Granularity` | `src/Xarchive0/Models/Enums/Granularity.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidOrdersFlowResponse` | `src/Xarchive0/Models/V1HyperliquidOrdersFlowResponse.cs` |
| `GetHyperliquidOrderFlowError` | `src/Xarchive0/Errors/GetHyperliquidOrderFlowError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidOrderHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidOrderHistory(GetHyperliquidOrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `status` ← `Status`, `order_type` ← `OrderType`, `triggered` ← `Triggered`, `user` ← `User`
- **Returns**: `V1HyperliquidOrdersHistoryResponse`
- **Error**: `ApiException<GetHyperliquidOrderHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidOrderHistoryRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidOrderHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidOrdersHistoryResponse` | `src/Xarchive0/Models/V1HyperliquidOrdersHistoryResponse.cs` |
| `GetHyperliquidOrderHistoryError` | `src/Xarchive0/Errors/GetHyperliquidOrderHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidTpsl

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidTpsl(GetHyperliquidTpslRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `user` ← `User`, `triggered` ← `Triggered`
- **Returns**: `V1HyperliquidOrdersTpslResponse`
- **Error**: `ApiException<GetHyperliquidTpslError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidTpslRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTpslRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidOrdersTpslResponse` | `src/Xarchive0/Models/V1HyperliquidOrdersTpslResponse.cs` |
| `GetHyperliquidTpslError` | `src/Xarchive0/Errors/GetHyperliquidTpslError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidTriggerLevels

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidTriggerLevels(GetHyperliquidTriggerLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`
- **Returns**: `ApiResponseTriggerLevels`
- **Error**: `ApiException<GetHyperliquidTriggerLevelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidTriggerLevelsRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTriggerLevelsRequest.cs` |
| `SideBid` | `src/Xarchive0/Models/Enums/SideBid.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTriggerLevels` | `src/Xarchive0/Models/ApiResponseTriggerLevels.cs` |
| `GetHyperliquidTriggerLevelsError` | `src/Xarchive0/Errors/GetHyperliquidTriggerLevelsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidTriggerLevelsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidTriggerLevelsHistory(GetHyperliquidTriggerLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `summary` ← `Summary`, `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`
- **Returns**: `ApiResponseTriggerLevelsHistory`
- **Error**: `ApiException<GetHyperliquidTriggerLevelsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidTriggerLevelsHistoryRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTriggerLevelsHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `SideBid` | `src/Xarchive0/Models/Enums/SideBid.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTriggerLevelsHistory` | `src/Xarchive0/Models/ApiResponseTriggerLevelsHistory.cs` |
| `GetHyperliquidTriggerLevelsHistoryError` | `src/Xarchive0/Errors/GetHyperliquidTriggerLevelsHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidTwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidTwap(GetHyperliquidTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTwapArray`
- **Error**: `ApiException<GetHyperliquidTwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidTwapRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTwapArray` | `src/Xarchive0/Models/ApiResponseTwapArray.cs` |
| `GetHyperliquidTwapError` | `src/Xarchive0/Errors/GetHyperliquidTwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidUserTwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidUserTwap(GetHyperliquidUserTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `User`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTwapArray`
- **Error**: `ApiException<GetHyperliquidUserTwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidUserTwapRequest` | `src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidUserTwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTwapArray` | `src/Xarchive0/Models/ApiResponseTwapArray.cs` |
| `GetHyperliquidUserTwapError` | `src/Xarchive0/Errors/GetHyperliquidUserTwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

