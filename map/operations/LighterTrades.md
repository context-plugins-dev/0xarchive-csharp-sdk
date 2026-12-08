<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterTrades — operations

Accessor: `client.LighterTrades` · Source: `src/Xarchive0/Api/LighterTrades.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLighterRecentTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterRecentTrades(GetLighterRecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `side` ← `Side`
- **Returns**: `ApiResponseLighterTradeArray`
- **Error**: `ApiException<GetLighterRecentTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterRecentTradesRequest` | `src/Xarchive0/Requests/LighterTrades/GetLighterRecentTradesRequest.cs` |
| `SideBuy` | `src/Xarchive0/Models/Enums/SideBuy.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterTradeArray` | `src/Xarchive0/Models/ApiResponseLighterTradeArray.cs` |
| `GetLighterRecentTradesError` | `src/Xarchive0/Errors/GetLighterRecentTradesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterTrades(GetLighterTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `side` ← `Side`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLighterTradeArray`
- **Error**: `ApiException<GetLighterTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterTradesRequest` | `src/Xarchive0/Requests/LighterTrades/GetLighterTradesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `SideBuy` | `src/Xarchive0/Models/Enums/SideBuy.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterTradeArray` | `src/Xarchive0/Models/ApiResponseLighterTradeArray.cs` |
| `GetLighterTradesError` | `src/Xarchive0/Errors/GetLighterTradesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

