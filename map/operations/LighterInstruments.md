<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterInstruments — operations

Accessor: `client.LighterInstruments` · Source: `src/Xarchive0/Api/LighterInstruments.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLighterInstrument

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterInstrument(GetLighterInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseLighterInstrument`
- **Error**: `ApiException<GetLighterInstrumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterInstrumentRequest` | `src/Xarchive0/Requests/LighterInstruments/GetLighterInstrumentRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterInstrument` | `src/Xarchive0/Models/ApiResponseLighterInstrument.cs` |
| `GetLighterInstrumentError` | `src/Xarchive0/Errors/GetLighterInstrumentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListLighterInstruments

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListLighterInstruments(ListLighterInstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseLighterInstrumentArray`
- **Error**: `ApiException<ListLighterInstrumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLighterInstrumentsRequest` | `src/Xarchive0/Requests/LighterInstruments/ListLighterInstrumentsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterInstrumentArray` | `src/Xarchive0/Models/ApiResponseLighterInstrumentArray.cs` |
| `ListLighterInstrumentsError` | `src/Xarchive0/Errors/ListLighterInstrumentsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

