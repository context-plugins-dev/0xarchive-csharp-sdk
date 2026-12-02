<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesTrades — operations

Accessor: `client.Hip4OutcomesTrades` · Source: `src/Xarchive0/Api/Hip4OutcomesTrades.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4RecentTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4RecentTrades(GetHip4RecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetHip4RecentTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4RecentTradesRequest` | `src/Xarchive0/Requests/Hip4OutcomesTrades/GetHip4RecentTradesRequest.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetHip4RecentTradesError` | `src/Xarchive0/Errors/GetHip4RecentTradesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4Trades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Trades(GetHip4TradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetHip4TradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4TradesRequest` | `src/Xarchive0/Requests/Hip4OutcomesTrades/GetHip4TradesRequest.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetHip4TradesError` | `src/Xarchive0/Errors/GetHip4TradesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

