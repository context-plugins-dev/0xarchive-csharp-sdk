<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesOrders — operations

Accessor: `client.Hip4OutcomesOrders` · Source: `src/Xarchive0/Api/Hip4OutcomesOrders.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4OrderFlow

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4OrderFlow(GetHip4OrderFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `granularity` ← `Granularity`
- **Returns**: `V1HyperliquidHip4OrdersFlowResponse`
- **Error**: `ApiException<GetHip4OrderFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4OrderFlowRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4OrderFlowRequest.cs` |
| `Granularity` | `src/Xarchive0/Models/Enums/Granularity.cs` |
| `V1HyperliquidHip4OrdersFlowResponse` | `src/Xarchive0/Models/V1HyperliquidHip4OrdersFlowResponse.cs` |
| `GetHip4OrderFlowError` | `src/Xarchive0/Errors/GetHip4OrderFlowError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4OrderHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4OrderHistory(GetHip4OrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `status` ← `Status`, `order_type` ← `OrderType`, `triggered` ← `Triggered`, `user` ← `User`
- **Returns**: `V1HyperliquidHip4OrdersHistoryResponse`
- **Error**: `ApiException<GetHip4OrderHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4OrderHistoryRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4OrderHistoryRequest.cs` |
| `Status0XArchiveHip3BuilderPerpsOrdersApi` | `src/Xarchive0/Models/Enums/Status0XArchiveHip3BuilderPerpsOrdersApi.cs` |
| `OrderType` | `src/Xarchive0/Models/Enums/OrderType.cs` |
| `V1HyperliquidHip4OrdersHistoryResponse` | `src/Xarchive0/Models/V1HyperliquidHip4OrdersHistoryResponse.cs` |
| `GetHip4OrderHistoryError` | `src/Xarchive0/Errors/GetHip4OrderHistoryError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4Tpsl

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Tpsl(GetHip4TpslRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `user` ← `User`
- **Returns**: `V1HyperliquidHip4OrdersTpslResponse`
- **Error**: `ApiException<GetHip4TpslError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4TpslRequest` | `src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4TpslRequest.cs` |
| `V1HyperliquidHip4OrdersTpslResponse` | `src/Xarchive0/Models/V1HyperliquidHip4OrdersTpslResponse.cs` |
| `GetHip4TpslError` | `src/Xarchive0/Errors/GetHip4TpslError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

