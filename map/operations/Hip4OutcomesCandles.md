<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesCandles — operations

Accessor: `client.Hip4OutcomesCandles` · Source: `src/Xarchive0/Api/Hip4OutcomesCandles.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4Candles

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Candles(GetHip4CandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseCandleArray`
- **Error**: `ApiException<GetHip4CandlesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4CandlesRequest` | `src/Xarchive0/Requests/Hip4OutcomesCandles/GetHip4CandlesRequest.cs` |
| `Interval0XArchiveHip3BuilderPerpsCandlesApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHip3BuilderPerpsCandlesApi.cs` |
| `ApiResponseCandleArray` | `src/Xarchive0/Models/ApiResponseCandleArray.cs` |
| `GetHip4CandlesError` | `src/Xarchive0/Errors/GetHip4CandlesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

