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
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterInstrumentRequest` | `src/Xarchive0/Requests/LighterInstruments/GetLighterInstrumentRequest.cs` |
| `ApiResponseLighterInstrument` | `src/Xarchive0/Models/ApiResponseLighterInstrument.cs` |
| `GetLighterInstrumentError` | `src/Xarchive0/Errors/GetLighterInstrumentError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### ListLighterInstruments

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListLighterInstruments(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseLighterInstrumentArray`
- **Error**: `ApiException<ListLighterInstrumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiResponseLighterInstrumentArray` | `src/Xarchive0/Models/ApiResponseLighterInstrumentArray.cs` |
| `ListLighterInstrumentsError` | `src/Xarchive0/Errors/ListLighterInstrumentsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

