<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsFunding — operations

Accessor: `client.Hip3BuilderPerpsFunding` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsFunding.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentHip3Funding

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentHip3Funding(GetCurrentHip3FundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseFundingRate`
- **Error**: `ApiException<GetCurrentHip3FundingError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentHip3FundingRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsFunding/GetCurrentHip3FundingRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFundingRate` | `src/Xarchive0/Models/ApiResponseFundingRate.cs` |
| `GetCurrentHip3FundingError` | `src/Xarchive0/Errors/GetCurrentHip3FundingError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3FundingHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3FundingHistory(GetHip3FundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseFundingRateArray`
- **Error**: `ApiException<GetHip3FundingHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3FundingHistoryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsFunding/GetHip3FundingHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFundingRateArray` | `src/Xarchive0/Models/ApiResponseFundingRateArray.cs` |
| `GetHip3FundingHistoryError` | `src/Xarchive0/Errors/GetHip3FundingHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

