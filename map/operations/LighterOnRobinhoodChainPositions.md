<!-- Generated file — do not edit; regenerated with the SDK. -->

# LighterOnRobinhoodChainPositions — operations

Accessor: `client.LighterOnRobinhoodChainPositions` · Source: `src/Xarchive0/Api/LighterOnRobinhoodChainPositions.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRhLighterAccountPositionChanges

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterAccountPositionChanges(GetRhLighterAccountPositionChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePositionChangeArray`
- **Error**: `ApiException<GetRhLighterAccountPositionChangesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterAccountPositionChangesRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountPositionChangesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePositionChangeArray` | `src/Xarchive0/Models/ApiResponsePositionChangeArray.cs` |
| `GetRhLighterAccountPositionChangesError` | `src/Xarchive0/Errors/GetRhLighterAccountPositionChangesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterAccountPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterAccountPositions(GetRhLighterAccountPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseWalletPositions`
- **Error**: `ApiException<GetRhLighterAccountPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterAccountPositionsRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountPositionsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWalletPositions` | `src/Xarchive0/Models/ApiResponseWalletPositions.cs` |
| `GetRhLighterAccountPositionsError` | `src/Xarchive0/Errors/GetRhLighterAccountPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterAccountPositionsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterAccountPositionsHistory(GetRhLighterAccountPositionsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePositionArray`
- **Error**: `ApiException<GetRhLighterAccountPositionsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterAccountPositionsHistoryRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountPositionsHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePositionArray` | `src/Xarchive0/Models/ApiResponsePositionArray.cs` |
| `GetRhLighterAccountPositionsHistoryError` | `src/Xarchive0/Errors/GetRhLighterAccountPositionsHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterAccountSummary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterAccountSummary(GetRhLighterAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Returns**: `ApiResponseAccountSummaryArray`
- **Error**: `ApiException<GetRhLighterAccountSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterAccountSummaryRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountSummaryRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseAccountSummaryArray` | `src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs` |
| `GetRhLighterAccountSummaryError` | `src/Xarchive0/Errors/GetRhLighterAccountSummaryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterAccountSummaryHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterAccountSummaryHistory(GetRhLighterAccountSummaryHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountIndex`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseAccountSummaryArray`
- **Error**: `ApiException<GetRhLighterAccountSummaryHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterAccountSummaryHistoryRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountSummaryHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseAccountSummaryArray` | `src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs` |
| `GetRhLighterAccountSummaryHistoryError` | `src/Xarchive0/Errors/GetRhLighterAccountSummaryHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterAllPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterAllPositions(GetRhLighterAllPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `hour` ← `Hour`, `include_system` ← `IncludeSystem`, `limit` ← `Limit`, `cursor` ← `Cursor`, `format` ← `Format`
- **Returns**: `ApiResponseMarketPositionArray`
- **Error**: `ApiException<GetRhLighterAllPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterAllPositionsRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAllPositionsRequest.cs` |
| `Format` | `src/Xarchive0/Models/Enums/Format.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionArray` | `src/Xarchive0/Models/ApiResponseMarketPositionArray.cs` |
| `GetRhLighterAllPositionsError` | `src/Xarchive0/Errors/GetRhLighterAllPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterMarketPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterMarketPositions(GetRhLighterMarketPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `hour` ← `Hour`, `side` ← `Side`, `min_value` ← `MinValue`, `include_system` ← `IncludeSystem`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseMarketPositionArray`
- **Error**: `ApiException<GetRhLighterMarketPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterMarketPositionsRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterMarketPositionsRequest.cs` |
| `Side0XarchiveHip3BuilderPerpsPositionsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3BuilderPerpsPositionsApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionArray` | `src/Xarchive0/Models/ApiResponseMarketPositionArray.cs` |
| `GetRhLighterMarketPositionsError` | `src/Xarchive0/Errors/GetRhLighterMarketPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetRhLighterMarketPositionsSummary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRhLighterMarketPositionsSummary(GetRhLighterMarketPositionsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `include_system` ← `IncludeSystem`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseMarketPositionsSummaryArray`
- **Error**: `ApiException<GetRhLighterMarketPositionsSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRhLighterMarketPositionsSummaryRequest` | `src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterMarketPositionsSummaryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionsSummaryArray` | `src/Xarchive0/Models/ApiResponseMarketPositionsSummaryArray.cs` |
| `GetRhLighterMarketPositionsSummaryError` | `src/Xarchive0/Errors/GetRhLighterMarketPositionsSummaryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

