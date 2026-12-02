<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidTrades — operations

Accessor: `client.HyperliquidTrades` · Source: `src/Xarchive0/Api/HyperliquidTrades.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidTrades(GetHyperliquidTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetHyperliquidTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidTradesRequest` | `src/Xarchive0/Requests/HyperliquidTrades/GetHyperliquidTradesRequest.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetHyperliquidTradesError` | `src/Xarchive0/Errors/GetHyperliquidTradesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

