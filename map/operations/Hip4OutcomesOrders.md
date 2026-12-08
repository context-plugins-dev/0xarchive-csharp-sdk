<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesOrders — operations

Accessor: `client.Hip4OutcomesOrders` · Source: `src/Xarchive0/Api/Hip4OutcomesOrders.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4OrderFlow

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4OrderFlow(GetHip4OrderFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`, `granularity` ← `Granularity`
- **Returns**: `V1HyperliquidHip4OrdersFlowResponse`
- **Error**: `ApiException<GetHip4OrderFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4OrderFlowRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4OrderFlowRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XarchiveHip3BuilderPerpsOrdersApi` | `src/Xarchive0/Models/Enums/Interval0XarchiveHip3BuilderPerpsOrdersApi.cs` |
| `Granularity` | `src/Xarchive0/Models/Enums/Granularity.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidHip4OrdersFlowResponse` | `src/Xarchive0/Models/V1HyperliquidHip4OrdersFlowResponse.cs` |
| `GetHip4OrderFlowError` | `src/Xarchive0/Errors/GetHip4OrderFlowError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip4OrderHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4OrderHistory(GetHip4OrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `status` ← `Status`, `order_type` ← `OrderType`, `triggered` ← `Triggered`, `user` ← `User`
- **Returns**: `V1HyperliquidHip4OrdersHistoryResponse`
- **Error**: `ApiException<GetHip4OrderHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4OrderHistoryRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4OrderHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidHip4OrdersHistoryResponse` | `src/Xarchive0/Models/V1HyperliquidHip4OrdersHistoryResponse.cs` |
| `GetHip4OrderHistoryError` | `src/Xarchive0/Errors/GetHip4OrderHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip4Tpsl

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Tpsl(GetHip4TpslRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `user` ← `User`, `triggered` ← `Triggered`
- **Returns**: `V1HyperliquidHip4OrdersTpslResponse`
- **Error**: `ApiException<GetHip4TpslError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4TpslRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4TpslRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidHip4OrdersTpslResponse` | `src/Xarchive0/Models/V1HyperliquidHip4OrdersTpslResponse.cs` |
| `GetHip4TpslError` | `src/Xarchive0/Errors/GetHip4TpslError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip4Twap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Twap(GetHip4TwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTwapArray`
- **Error**: `ApiException<GetHip4TwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4TwapRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4TwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTwapArray` | `src/Xarchive0/Models/ApiResponseTwapArray.cs` |
| `GetHip4TwapError` | `src/Xarchive0/Errors/GetHip4TwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip4UserTwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4UserTwap(GetHip4UserTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `User`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTwapArray`
- **Error**: `ApiException<GetHip4UserTwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4UserTwapRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4UserTwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTwapArray` | `src/Xarchive0/Models/ApiResponseTwapArray.cs` |
| `GetHip4UserTwapError` | `src/Xarchive0/Errors/GetHip4UserTwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

