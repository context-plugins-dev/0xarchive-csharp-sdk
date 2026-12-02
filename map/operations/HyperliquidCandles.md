<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidCandles — operations

Accessor: `client.HyperliquidCandles` · Source: `src/Xarchive0/Api/HyperliquidCandles.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidCandles

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidCandles(GetHyperliquidCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseCandleArray`
- **Error**: `ApiException<GetHyperliquidCandlesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidCandlesRequest` | `src/Xarchive0/Requests/HyperliquidCandles/GetHyperliquidCandlesRequest.cs` |
| `Interval0XArchiveHip3BuilderPerpsCandlesApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHip3BuilderPerpsCandlesApi.cs` |
| `ApiResponseCandleArray` | `src/Xarchive0/Models/ApiResponseCandleArray.cs` |
| `GetHyperliquidCandlesError` | `src/Xarchive0/Errors/GetHyperliquidCandlesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

