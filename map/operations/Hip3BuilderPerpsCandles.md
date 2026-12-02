<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsCandles — operations

Accessor: `client.Hip3BuilderPerpsCandles` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsCandles.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3Candles

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Candles(GetHip3CandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseCandleArray`
- **Error**: `ApiException<GetHip3CandlesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3CandlesRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsCandles/GetHip3CandlesRequest.cs` |
| `Interval0XArchiveHip3BuilderPerpsCandlesApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHip3BuilderPerpsCandlesApi.cs` |
| `ApiResponseCandleArray` | `src/Xarchive0/Models/ApiResponseCandleArray.cs` |
| `GetHip3CandlesError` | `src/Xarchive0/Errors/GetHip3CandlesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

