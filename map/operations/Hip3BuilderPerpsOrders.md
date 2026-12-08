<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsOrders — operations

Accessor: `client.Hip3BuilderPerpsOrders` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsOrders.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3OrderFlow

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3OrderFlow(GetHip3OrderFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`, `granularity` ← `Granularity`
- **Returns**: `V1HyperliquidHip3OrdersFlowResponse`
- **Error**: `ApiException<GetHip3OrderFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3OrderFlowRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3OrderFlowRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XarchiveHip3BuilderPerpsOrdersApi` | `src/Xarchive0/Models/Enums/Interval0XarchiveHip3BuilderPerpsOrdersApi.cs` |
| `Granularity` | `src/Xarchive0/Models/Enums/Granularity.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidHip3OrdersFlowResponse` | `src/Xarchive0/Models/V1HyperliquidHip3OrdersFlowResponse.cs` |
| `GetHip3OrderFlowError` | `src/Xarchive0/Errors/GetHip3OrderFlowError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3OrderHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3OrderHistory(GetHip3OrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `status` ← `Status`, `order_type` ← `OrderType`, `triggered` ← `Triggered`, `user` ← `User`
- **Returns**: `V1HyperliquidHip3OrdersHistoryResponse`
- **Error**: `ApiException<GetHip3OrderHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3OrderHistoryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3OrderHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidHip3OrdersHistoryResponse` | `src/Xarchive0/Models/V1HyperliquidHip3OrdersHistoryResponse.cs` |
| `GetHip3OrderHistoryError` | `src/Xarchive0/Errors/GetHip3OrderHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3Tpsl

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Tpsl(GetHip3TpslRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `user` ← `User`, `triggered` ← `Triggered`
- **Returns**: `V1HyperliquidHip3OrdersTpslResponse`
- **Error**: `ApiException<GetHip3TpslError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3TpslRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3TpslRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1HyperliquidHip3OrdersTpslResponse` | `src/Xarchive0/Models/V1HyperliquidHip3OrdersTpslResponse.cs` |
| `GetHip3TpslError` | `src/Xarchive0/Errors/GetHip3TpslError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3Twap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Twap(GetHip3TwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTwapArray`
- **Error**: `ApiException<GetHip3TwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3TwapRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3TwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTwapArray` | `src/Xarchive0/Models/ApiResponseTwapArray.cs` |
| `GetHip3TwapError` | `src/Xarchive0/Errors/GetHip3TwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3UserTwap

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3UserTwap(GetHip3UserTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `User`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTwapArray`
- **Error**: `ApiException<GetHip3UserTwapError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3UserTwapRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3UserTwapRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTwapArray` | `src/Xarchive0/Models/ApiResponseTwapArray.cs` |
| `GetHip3UserTwapError` | `src/Xarchive0/Errors/GetHip3UserTwapError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

