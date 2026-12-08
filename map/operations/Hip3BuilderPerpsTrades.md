<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsTrades — operations

Accessor: `client.Hip3BuilderPerpsTrades` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsTrades.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3RecentTrades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3RecentTrades(GetHip3RecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `side` ← `Side`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetHip3RecentTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3RecentTradesRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsTrades/GetHip3RecentTradesRequest.cs` |
| `SideBuy` | `src/Xarchive0/Models/Enums/SideBuy.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetHip3RecentTradesError` | `src/Xarchive0/Errors/GetHip3RecentTradesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3Trades

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Trades(GetHip3TradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `side` ← `Side`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseTradeArray`
- **Error**: `ApiException<GetHip3TradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3TradesRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsTrades/GetHip3TradesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `SideBuy` | `src/Xarchive0/Models/Enums/SideBuy.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTradeArray` | `src/Xarchive0/Models/ApiResponseTradeArray.cs` |
| `GetHip3TradesError` | `src/Xarchive0/Errors/GetHip3TradesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

