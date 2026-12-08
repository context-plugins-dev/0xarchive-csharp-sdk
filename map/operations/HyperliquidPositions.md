<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidPositions — operations

Accessor: `client.HyperliquidPositions` · Source: `src/Xarchive0/Api/HyperliquidPositions.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHyperliquidAllPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidAllPositions(GetHyperliquidAllPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `hour` ← `Hour`, `limit` ← `Limit`, `cursor` ← `Cursor`, `format` ← `Format`
- **Returns**: `ApiResponseMarketPositionArray`
- **Error**: `ApiException<GetHyperliquidAllPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidAllPositionsRequest` | `src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidAllPositionsRequest.cs` |
| `Format` | `src/Xarchive0/Models/Enums/Format.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionArray` | `src/Xarchive0/Models/ApiResponseMarketPositionArray.cs` |
| `GetHyperliquidAllPositionsError` | `src/Xarchive0/Errors/GetHyperliquidAllPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidMarketPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidMarketPositions(GetHyperliquidMarketPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `hour` ← `Hour`, `side` ← `Side`, `min_value` ← `MinValue`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseMarketPositionArray`
- **Error**: `ApiException<GetHyperliquidMarketPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidMarketPositionsRequest` | `src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidMarketPositionsRequest.cs` |
| `Side0XarchiveHip3BuilderPerpsPositionsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3BuilderPerpsPositionsApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionArray` | `src/Xarchive0/Models/ApiResponseMarketPositionArray.cs` |
| `GetHyperliquidMarketPositionsError` | `src/Xarchive0/Errors/GetHyperliquidMarketPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidMarketPositionsSummary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidMarketPositionsSummary(GetHyperliquidMarketPositionsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseMarketPositionsSummaryArray`
- **Error**: `ApiException<GetHyperliquidMarketPositionsSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidMarketPositionsSummaryRequest` | `src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidMarketPositionsSummaryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionsSummaryArray` | `src/Xarchive0/Models/ApiResponseMarketPositionsSummaryArray.cs` |
| `GetHyperliquidMarketPositionsSummaryError` | `src/Xarchive0/Errors/GetHyperliquidMarketPositionsSummaryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidWalletAccount

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidWalletAccount(GetHyperliquidWalletAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Returns**: `ApiResponseAccountSummaryArray`
- **Error**: `ApiException<GetHyperliquidWalletAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidWalletAccountRequest` | `src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletAccountRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseAccountSummaryArray` | `src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs` |
| `GetHyperliquidWalletAccountError` | `src/Xarchive0/Errors/GetHyperliquidWalletAccountError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidWalletAccountHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidWalletAccountHistory(GetHyperliquidWalletAccountHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseAccountSummaryArray`
- **Error**: `ApiException<GetHyperliquidWalletAccountHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidWalletAccountHistoryRequest` | `src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletAccountHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseAccountSummaryArray` | `src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs` |
| `GetHyperliquidWalletAccountHistoryError` | `src/Xarchive0/Errors/GetHyperliquidWalletAccountHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidWalletFunding

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidWalletFunding(GetHyperliquidWalletFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseFundingPaymentArray`
- **Error**: `ApiException<GetHyperliquidWalletFundingError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidWalletFundingRequest` | `src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletFundingRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFundingPaymentArray` | `src/Xarchive0/Models/ApiResponseFundingPaymentArray.cs` |
| `GetHyperliquidWalletFundingError` | `src/Xarchive0/Errors/GetHyperliquidWalletFundingError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidWalletPositionChanges

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidWalletPositionChanges(GetHyperliquidWalletPositionChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePositionChangeArray`
- **Error**: `ApiException<GetHyperliquidWalletPositionChangesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidWalletPositionChangesRequest` | `src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletPositionChangesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePositionChangeArray` | `src/Xarchive0/Models/ApiResponsePositionChangeArray.cs` |
| `GetHyperliquidWalletPositionChangesError` | `src/Xarchive0/Errors/GetHyperliquidWalletPositionChangesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidWalletPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidWalletPositions(GetHyperliquidWalletPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseWalletPositions`
- **Error**: `ApiException<GetHyperliquidWalletPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidWalletPositionsRequest` | `src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletPositionsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWalletPositions` | `src/Xarchive0/Models/ApiResponseWalletPositions.cs` |
| `GetHyperliquidWalletPositionsError` | `src/Xarchive0/Errors/GetHyperliquidWalletPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidWalletPositionsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidWalletPositionsHistory(GetHyperliquidWalletPositionsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePositionArray`
- **Error**: `ApiException<GetHyperliquidWalletPositionsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidWalletPositionsHistoryRequest` | `src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletPositionsHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePositionArray` | `src/Xarchive0/Models/ApiResponsePositionArray.cs` |
| `GetHyperliquidWalletPositionsHistoryError` | `src/Xarchive0/Errors/GetHyperliquidWalletPositionsHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

