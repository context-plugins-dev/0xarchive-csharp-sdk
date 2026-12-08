<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterPositions — operations

Accessor: `client.LighterPositions` · Source: `src/Xarchive0/Api/LighterPositions.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLighterAccountPositionChanges

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterAccountPositionChanges(GetLighterAccountPositionChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePositionChangeArray`
- **Error**: `ApiException<GetLighterAccountPositionChangesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterAccountPositionChangesRequest` | `src/Xarchive0/Requests/LighterPositions/GetLighterAccountPositionChangesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePositionChangeArray` | `src/Xarchive0/Models/ApiResponsePositionChangeArray.cs` |
| `GetLighterAccountPositionChangesError` | `src/Xarchive0/Errors/GetLighterAccountPositionChangesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterAccountPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterAccountPositions(GetLighterAccountPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseWalletPositions`
- **Error**: `ApiException<GetLighterAccountPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterAccountPositionsRequest` | `src/Xarchive0/Requests/LighterPositions/GetLighterAccountPositionsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWalletPositions` | `src/Xarchive0/Models/ApiResponseWalletPositions.cs` |
| `GetLighterAccountPositionsError` | `src/Xarchive0/Errors/GetLighterAccountPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterAccountPositionsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterAccountPositionsHistory(GetLighterAccountPositionsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePositionArray`
- **Error**: `ApiException<GetLighterAccountPositionsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterAccountPositionsHistoryRequest` | `src/Xarchive0/Requests/LighterPositions/GetLighterAccountPositionsHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePositionArray` | `src/Xarchive0/Models/ApiResponsePositionArray.cs` |
| `GetLighterAccountPositionsHistoryError` | `src/Xarchive0/Errors/GetLighterAccountPositionsHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterAccountSummary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterAccountSummary(GetLighterAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Returns**: `ApiResponseAccountSummaryArray`
- **Error**: `ApiException<GetLighterAccountSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterAccountSummaryRequest` | `src/Xarchive0/Requests/LighterPositions/GetLighterAccountSummaryRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseAccountSummaryArray` | `src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs` |
| `GetLighterAccountSummaryError` | `src/Xarchive0/Errors/GetLighterAccountSummaryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterAccountSummaryHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterAccountSummaryHistory(GetLighterAccountSummaryHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseAccountSummaryArray`
- **Error**: `ApiException<GetLighterAccountSummaryHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterAccountSummaryHistoryRequest` | `src/Xarchive0/Requests/LighterPositions/GetLighterAccountSummaryHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseAccountSummaryArray` | `src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs` |
| `GetLighterAccountSummaryHistoryError` | `src/Xarchive0/Errors/GetLighterAccountSummaryHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterAccountsByL1

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterAccountsByL1(GetLighterAccountsByL1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `L1Address`
- **Query params (wire ← C#)**: `l1_address` ← `L1Address`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseLighterL1Accounts`
- **Error**: `ApiException<GetLighterAccountsByL1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterAccountsByL1Request` | `src/Xarchive0/Requests/LighterPositions/GetLighterAccountsByL1Request.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseLighterL1Accounts` | `src/Xarchive0/Models/ApiResponseLighterL1Accounts.cs` |
| `GetLighterAccountsByL1Error` | `src/Xarchive0/Errors/GetLighterAccountsByL1Error.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterAllPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterAllPositions(GetLighterAllPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `hour` ← `Hour`, `include_system` ← `IncludeSystem`, `limit` ← `Limit`, `cursor` ← `Cursor`, `format` ← `Format`
- **Returns**: `ApiResponseMarketPositionArray`
- **Error**: `ApiException<GetLighterAllPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterAllPositionsRequest` | `src/Xarchive0/Requests/LighterPositions/GetLighterAllPositionsRequest.cs` |
| `Format` | `src/Xarchive0/Models/Enums/Format.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionArray` | `src/Xarchive0/Models/ApiResponseMarketPositionArray.cs` |
| `GetLighterAllPositionsError` | `src/Xarchive0/Errors/GetLighterAllPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterMarketPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterMarketPositions(GetLighterMarketPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `hour` ← `Hour`, `side` ← `Side`, `min_value` ← `MinValue`, `include_system` ← `IncludeSystem`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseMarketPositionArray`
- **Error**: `ApiException<GetLighterMarketPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterMarketPositionsRequest` | `src/Xarchive0/Requests/LighterPositions/GetLighterMarketPositionsRequest.cs` |
| `Side0XarchiveHip3BuilderPerpsPositionsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3BuilderPerpsPositionsApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionArray` | `src/Xarchive0/Models/ApiResponseMarketPositionArray.cs` |
| `GetLighterMarketPositionsError` | `src/Xarchive0/Errors/GetLighterMarketPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLighterMarketPositionsSummary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLighterMarketPositionsSummary(GetLighterMarketPositionsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `include_system` ← `IncludeSystem`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseMarketPositionsSummaryArray`
- **Error**: `ApiException<GetLighterMarketPositionsSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLighterMarketPositionsSummaryRequest` | `src/Xarchive0/Requests/LighterPositions/GetLighterMarketPositionsSummaryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionsSummaryArray` | `src/Xarchive0/Models/ApiResponseMarketPositionsSummaryArray.cs` |
| `GetLighterMarketPositionsSummaryError` | `src/Xarchive0/Errors/GetLighterMarketPositionsSummaryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

