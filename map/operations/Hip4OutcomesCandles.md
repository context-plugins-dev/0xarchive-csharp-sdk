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
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4CandlesRequest` | `src/Xarchive0/Requests/Hip4OutcomesCandles/GetHip4CandlesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XarchiveHip3BuilderPerpsCandlesApi` | `src/Xarchive0/Models/Enums/Interval0XarchiveHip3BuilderPerpsCandlesApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseCandleArray` | `src/Xarchive0/Models/ApiResponseCandleArray.cs` |
| `GetHip4CandlesError` | `src/Xarchive0/Errors/GetHip4CandlesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

