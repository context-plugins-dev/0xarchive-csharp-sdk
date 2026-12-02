<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterCandles — operations

Accessor: `client.LighterCandles` · Source: `src/Xarchive0/Api/LighterCandles.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLighterCandles

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterCandles(GetLighterCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseCandleArray`
- **Error**: `ApiException<GetLighterCandlesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterCandlesRequest` | `src/Xarchive0/Requests/LighterCandles/GetLighterCandlesRequest.cs` |
| `Interval0XArchiveHip3BuilderPerpsCandlesApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHip3BuilderPerpsCandlesApi.cs` |
| `ApiResponseCandleArray` | `src/Xarchive0/Models/ApiResponseCandleArray.cs` |
| `GetLighterCandlesError` | `src/Xarchive0/Errors/GetLighterCandlesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

