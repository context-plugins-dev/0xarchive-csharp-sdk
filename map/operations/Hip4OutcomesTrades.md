<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesTrades — operations

Accessor: `client.Hip4OutcomesTrades` · Source: `src/Xarchive0/Api/Hip4OutcomesTrades.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4RecentTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4RecentTrades(GetHip4RecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `side` ← `Side`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetHip4RecentTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4RecentTradesRequest` | `src/Xarchive0/Requests/Hip4OutcomesTrades/GetHip4RecentTradesRequest.cs` |
| `SideBuy` | `src/Xarchive0/Models/Enums/SideBuy.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetHip4RecentTradesError` | `src/Xarchive0/Errors/GetHip4RecentTradesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip4Trades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Trades(GetHip4TradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `side` ← `Side`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetHip4TradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4TradesRequest` | `src/Xarchive0/Requests/Hip4OutcomesTrades/GetHip4TradesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `SideBuy` | `src/Xarchive0/Models/Enums/SideBuy.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetHip4TradesError` | `src/Xarchive0/Errors/GetHip4TradesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

