<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOnRobinhoodChainCandles — operations

Accessor: `client.LighterOnRobinhoodChainCandles` · Source: `src/Xarchive0/Api/LighterOnRobinhoodChainCandles.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRhLighterCandles

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterCandles(GetRhLighterCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `interval` ← `Interval`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseCandleArray0XArchiveLighterOnRobinhoodChainCandlesApi`
- **Error**: `ApiException<GetRhLighterCandlesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterCandlesRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainCandles/GetRhLighterCandlesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval0XArchiveHip3BuilderPerpsCandlesApi` | `src/Xarchive0/Models/Enums/Interval0XArchiveHip3BuilderPerpsCandlesApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseCandleArray0XArchiveLighterOnRobinhoodChainCandlesApi` | `src/Xarchive0/Models/ApiResponseCandleArray0XArchiveLighterOnRobinhoodChainCandlesApi.cs` |
| `GetRhLighterCandlesError` | `src/Xarchive0/Errors/GetRhLighterCandlesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

