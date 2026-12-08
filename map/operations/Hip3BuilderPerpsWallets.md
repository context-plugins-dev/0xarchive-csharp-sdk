<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsWallets — operations

Accessor: `client.Hip3BuilderPerpsWallets` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsWallets.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ClassifyHip3Wallets

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ClassifyHip3Wallets(ClassifyHip3WalletsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `min_orders` ← `MinOrders`, `min_volume_usd` ← `MinVolumeUsd`, `sort` ← `Sort`, `order` ← `Order`, `limit` ← `Limit`, `offset` ← `Offset`, `uses_twap` ← `UsesTwap`, `uses_priority_gas` ← `UsesPriorityGas`, `min_cancel_rate` ← `MinCancelRate`, `max_cancel_rate` ← `MaxCancelRate`, `date` ← `Date`
- **Returns**: `ApiResponseWalletClassifyData`
- **Error**: `ApiException<ClassifyHip3WalletsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClassifyHip3WalletsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsWallets/ClassifyHip3WalletsRequest.cs` |
| `Sort` | `src/Xarchive0/Models/Enums/Sort.cs` |
| `Order` | `src/Xarchive0/Models/Enums/Order.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWalletClassifyData` | `src/Xarchive0/Models/ApiResponseWalletClassifyData.cs` |
| `ClassifyHip3WalletsError` | `src/Xarchive0/Errors/ClassifyHip3WalletsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3WalletProfile

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3WalletProfile(GetHip3WalletProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `coin` ← `Coin`, `hours` ← `Hours`
- **Returns**: `ApiResponseWalletProfile`
- **Error**: `ApiException<GetHip3WalletProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3WalletProfileRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsWallets/GetHip3WalletProfileRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWalletProfile` | `src/Xarchive0/Models/ApiResponseWalletProfile.cs` |
| `GetHip3WalletProfileError` | `src/Xarchive0/Errors/GetHip3WalletProfileError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

