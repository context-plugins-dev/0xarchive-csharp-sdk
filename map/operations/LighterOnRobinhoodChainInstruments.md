<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOnRobinhoodChainInstruments — operations

Accessor: `client.LighterOnRobinhoodChainInstruments` · Source: `src/Xarchive0/Api/LighterOnRobinhoodChainInstruments.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRhLighterInstrument

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterInstrument(GetRhLighterInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseLighterInstrument`
- **Error**: `ApiException<GetRhLighterInstrumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterInstrumentRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainInstruments/GetRhLighterInstrumentRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterInstrument` | `src/Xarchive0/Models/ApiResponseLighterInstrument.cs` |
| `GetRhLighterInstrumentError` | `src/Xarchive0/Errors/GetRhLighterInstrumentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListRhLighterInstruments

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListRhLighterInstruments(ListRhLighterInstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseLighterInstrumentArray`
- **Error**: `ApiException<ListRhLighterInstrumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRhLighterInstrumentsRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainInstruments/ListRhLighterInstrumentsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterInstrumentArray` | `src/Xarchive0/Models/ApiResponseLighterInstrumentArray.cs` |
| `ListRhLighterInstrumentsError` | `src/Xarchive0/Errors/ListRhLighterInstrumentsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

