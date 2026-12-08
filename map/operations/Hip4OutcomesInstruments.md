<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesInstruments — operations

Accessor: `client.Hip4OutcomesInstruments` · Source: `src/Xarchive0/Api/Hip4OutcomesInstruments.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4Instrument

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Instrument(GetHip4InstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseHip4Outcome`
- **Error**: `ApiException<GetHip4InstrumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4InstrumentRequest` | `src/Xarchive0/Requests/Hip4OutcomesInstruments/GetHip4InstrumentRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip4Outcome` | `src/Xarchive0/Models/ApiResponseHip4Outcome.cs` |
| `GetHip4InstrumentError` | `src/Xarchive0/Errors/GetHip4InstrumentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListHip4Instruments

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListHip4Instruments(ListHip4InstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseHip4OutcomeArray`
- **Error**: `ApiException<ListHip4InstrumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHip4InstrumentsRequest` | `src/Xarchive0/Requests/Hip4OutcomesInstruments/ListHip4InstrumentsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip4OutcomeArray` | `src/Xarchive0/Models/ApiResponseHip4OutcomeArray.cs` |
| `ListHip4InstrumentsError` | `src/Xarchive0/Errors/ListHip4InstrumentsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

