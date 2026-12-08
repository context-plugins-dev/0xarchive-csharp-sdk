<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidWallets — operations

Accessor: `client.HyperliquidWallets` · Source: `src/Xarchive0/Api/HyperliquidWallets.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ClassifyHyperliquidWallets

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ClassifyHyperliquidWallets(ClassifyHyperliquidWalletsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `min_orders` ← `MinOrders`, `min_volume_usd` ← `MinVolumeUsd`, `sort` ← `Sort`, `order` ← `Order`, `limit` ← `Limit`, `offset` ← `Offset`, `uses_twap` ← `UsesTwap`, `uses_priority_gas` ← `UsesPriorityGas`, `min_cancel_rate` ← `MinCancelRate`, `max_cancel_rate` ← `MaxCancelRate`, `date` ← `Date`
- **Returns**: `ApiResponseWalletClassifyData`
- **Error**: `ApiException<ClassifyHyperliquidWalletsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClassifyHyperliquidWalletsRequest` | `src/Xarchive0/Requests/HyperliquidWallets/ClassifyHyperliquidWalletsRequest.cs` |
| `Sort` | `src/Xarchive0/Models/Enums/Sort.cs` |
| `Order` | `src/Xarchive0/Models/Enums/Order.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWalletClassifyData` | `src/Xarchive0/Models/ApiResponseWalletClassifyData.cs` |
| `ClassifyHyperliquidWalletsError` | `src/Xarchive0/Errors/ClassifyHyperliquidWalletsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidWalletProfile

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidWalletProfile(GetHyperliquidWalletProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `coin` ← `Coin`, `hours` ← `Hours`
- **Returns**: `ApiResponseWalletProfile`
- **Error**: `ApiException<GetHyperliquidWalletProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidWalletProfileRequest` | `src/Xarchive0/Requests/HyperliquidWallets/GetHyperliquidWalletProfileRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWalletProfile` | `src/Xarchive0/Models/ApiResponseWalletProfile.cs` |
| `GetHyperliquidWalletProfileError` | `src/Xarchive0/Errors/GetHyperliquidWalletProfileError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

