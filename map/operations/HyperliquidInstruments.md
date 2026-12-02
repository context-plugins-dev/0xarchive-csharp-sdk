<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidInstruments — operations

Accessor: `client.HyperliquidInstruments` · Source: `src/Xarchive0/Api/HyperliquidInstruments.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidInstrument

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidInstrument(GetHyperliquidInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseInstrument`
- **Error**: `ApiException<GetHyperliquidInstrumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidInstrumentRequest` | `src/Xarchive0/Requests/HyperliquidInstruments/GetHyperliquidInstrumentRequest.cs` |
| `ApiResponseInstrument` | `src/Xarchive0/Models/ApiResponseInstrument.cs` |
| `GetHyperliquidInstrumentError` | `src/Xarchive0/Errors/GetHyperliquidInstrumentError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### ListHyperliquidInstruments

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListHyperliquidInstruments(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseInstrumentArray`
- **Error**: `ApiException<ListHyperliquidInstrumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiResponseInstrumentArray` | `src/Xarchive0/Models/ApiResponseInstrumentArray.cs` |
| `ListHyperliquidInstrumentsError` | `src/Xarchive0/Errors/ListHyperliquidInstrumentsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

