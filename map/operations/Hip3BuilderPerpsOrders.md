<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsOrders — operations

Accessor: `client.Hip3BuilderPerpsOrders` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsOrders.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3OrderFlow

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3OrderFlow(GetHip3OrderFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `granularity` ← `Granularity`
- **Returns**: `V1HyperliquidHip3OrdersFlowResponse`
- **Error**: `ApiException<GetHip3OrderFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3OrderFlowRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3OrderFlowRequest.cs` |
| `Granularity` | `src/Xarchive0/Models/Enums/Granularity.cs` |
| `V1HyperliquidHip3OrdersFlowResponse` | `src/Xarchive0/Models/V1HyperliquidHip3OrdersFlowResponse.cs` |
| `GetHip3OrderFlowError` | `src/Xarchive0/Errors/GetHip3OrderFlowError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip3OrderHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3OrderHistory(GetHip3OrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `status` ← `Status`, `order_type` ← `OrderType`, `triggered` ← `Triggered`, `user` ← `User`
- **Returns**: `V1HyperliquidHip3OrdersHistoryResponse`
- **Error**: `ApiException<GetHip3OrderHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3OrderHistoryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3OrderHistoryRequest.cs` |
| `Status0XArchiveHip3BuilderPerpsOrdersApi` | `src/Xarchive0/Models/Enums/Status0XArchiveHip3BuilderPerpsOrdersApi.cs` |
| `OrderType` | `src/Xarchive0/Models/Enums/OrderType.cs` |
| `V1HyperliquidHip3OrdersHistoryResponse` | `src/Xarchive0/Models/V1HyperliquidHip3OrdersHistoryResponse.cs` |
| `GetHip3OrderHistoryError` | `src/Xarchive0/Errors/GetHip3OrderHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip3Tpsl

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Tpsl(GetHip3TpslRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `user` ← `User`
- **Returns**: `V1HyperliquidHip3OrdersTpslResponse`
- **Error**: `ApiException<GetHip3TpslError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3TpslRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3TpslRequest.cs` |
| `V1HyperliquidHip3OrdersTpslResponse` | `src/Xarchive0/Models/V1HyperliquidHip3OrdersTpslResponse.cs` |
| `GetHip3TpslError` | `src/Xarchive0/Errors/GetHip3TpslError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

