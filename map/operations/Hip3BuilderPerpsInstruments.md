<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsInstruments — operations

Accessor: `client.Hip3BuilderPerpsInstruments` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsInstruments.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3Instrument

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3Instrument(GetHip3InstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseHip3Instrument`
- **Error**: `ApiException<GetHip3InstrumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3InstrumentRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsInstruments/GetHip3InstrumentRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip3Instrument` | `src/Xarchive0/Models/ApiResponseHip3Instrument.cs` |
| `GetHip3InstrumentError` | `src/Xarchive0/Errors/GetHip3InstrumentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListHip3Instruments

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListHip3Instruments(ListHip3InstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseHip3InstrumentArray`
- **Error**: `ApiException<ListHip3InstrumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHip3InstrumentsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsInstruments/ListHip3InstrumentsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip3InstrumentArray` | `src/Xarchive0/Models/ApiResponseHip3InstrumentArray.cs` |
| `ListHip3InstrumentsError` | `src/Xarchive0/Errors/ListHip3InstrumentsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

