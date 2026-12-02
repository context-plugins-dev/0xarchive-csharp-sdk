<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidSpotCandles — operations

Accessor: `client.HyperliquidSpotCandles` · Source: `src/Xarchive0/Api/HyperliquidSpotCandles.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSpotCandles

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetSpotCandles(GetSpotCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseCandleArray`
- **Error**: `ApiException<GetSpotCandlesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSpotCandlesRequest` | `src/Xarchive0/Requests/HyperliquidSpotCandles/GetSpotCandlesRequest.cs` |
| `Interval0XArchiveHip3BuilderPerpsCandlesApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHip3BuilderPerpsCandlesApi.cs` |
| `ApiResponseCandleArray` | `src/Xarchive0/Models/ApiResponseCandleArray.cs` |
| `GetSpotCandlesError` | `src/Xarchive0/Errors/GetSpotCandlesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

