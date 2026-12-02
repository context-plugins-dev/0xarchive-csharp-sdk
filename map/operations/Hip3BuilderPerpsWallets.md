<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsWallets — operations

Accessor: `client.Hip3BuilderPerpsWallets` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsWallets.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ClassifyHip3Wallets

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ClassifyHip3Wallets(ClassifyHip3WalletsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `min_orders` ← `MinOrders`, `min_volume_usd` ← `MinVolumeUsd`, `sort` ← `Sort`, `order` ← `Order`, `limit` ← `Limit`, `offset` ← `Offset`, `uses_twap` ← `UsesTwap`, `uses_priority_gas` ← `UsesPriorityGas`, `min_cancel_rate` ← `MinCancelRate`, `max_cancel_rate` ← `MaxCancelRate`, `date` ← `Date`
- **Returns**: `ApiResponseWalletClassifyData`
- **Error**: `ApiException<ClassifyHip3WalletsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClassifyHip3WalletsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsWallets/ClassifyHip3WalletsRequest.cs` |
| `Sort` | `src/Xarchive0/Models/Enums/Sort.cs` |
| `Order` | `src/Xarchive0/Models/Enums/Order.cs` |
| `ApiResponseWalletClassifyData` | `src/Xarchive0/Models/ApiResponseWalletClassifyData.cs` |
| `ClassifyHip3WalletsError` | `src/Xarchive0/Errors/ClassifyHip3WalletsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

