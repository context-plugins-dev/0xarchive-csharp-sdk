<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOnRobinhoodChainTrades — operations

Accessor: `client.LighterOnRobinhoodChainTrades` · Source: `src/Xarchive0/Api/LighterOnRobinhoodChainTrades.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRhLighterRecentTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterRecentTrades(GetRhLighterRecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `side` ← `Side`
- **Returns**: `ApiResponseLighterTradeArray`
- **Error**: `ApiException<GetRhLighterRecentTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterRecentTradesRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainTrades/GetRhLighterRecentTradesRequest.cs` |
| `Side10XArchiveLighterOnRobinhoodChainTradesApi` | `src/Xarchive0/Models/Enums/Side10XArchiveLighterOnRobinhoodChainTradesApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterTradeArray` | `src/Xarchive0/Models/ApiResponseLighterTradeArray.cs` |
| `GetRhLighterRecentTradesError` | `src/Xarchive0/Errors/GetRhLighterRecentTradesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterTrades(GetRhLighterTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `side` ← `Side`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLighterTradeArray`
- **Error**: `ApiException<GetRhLighterTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterTradesRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainTrades/GetRhLighterTradesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Side10XArchiveLighterOnRobinhoodChainTradesApi` | `src/Xarchive0/Models/Enums/Side10XArchiveLighterOnRobinhoodChainTradesApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterTradeArray` | `src/Xarchive0/Models/ApiResponseLighterTradeArray.cs` |
| `GetRhLighterTradesError` | `src/Xarchive0/Errors/GetRhLighterTradesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

