<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterTrades — operations

Accessor: `client.LighterTrades` · Source: `src/Xarchive0/Api/LighterTrades.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLighterRecentTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterRecentTrades(GetLighterRecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `limit` ← `Limit`
- **Returns**: `ApiResponseLighterTradeArray0XArchiveLighterTradesApi`
- **Error**: `ApiException<GetLighterRecentTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterRecentTradesRequest` | `src/Xarchive0/Requests/LighterTrades/GetLighterRecentTradesRequest.cs` |
| `ApiResponseLighterTradeArray0XArchiveLighterTradesApi` | `src/Xarchive0/Models/ApiResponseLighterTradeArray0XArchiveLighterTradesApi.cs` |
| `GetLighterRecentTradesError` | `src/Xarchive0/Errors/GetLighterRecentTradesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetLighterTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterTrades(GetLighterTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseLighterTradeArray0XArchiveLighterTradesApi`
- **Error**: `ApiException<GetLighterTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterTradesRequest` | `src/Xarchive0/Requests/LighterTrades/GetLighterTradesRequest.cs` |
| `ApiResponseLighterTradeArray0XArchiveLighterTradesApi` | `src/Xarchive0/Models/ApiResponseLighterTradeArray0XArchiveLighterTradesApi.cs` |
| `GetLighterTradesError` | `src/Xarchive0/Errors/GetLighterTradesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

