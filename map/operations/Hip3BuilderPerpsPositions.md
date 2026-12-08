<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsPositions — operations

Accessor: `client.Hip3BuilderPerpsPositions` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsPositions.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3AllPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3AllPositions(GetHip3AllPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `hour` ← `Hour`, `limit` ← `Limit`, `cursor` ← `Cursor`, `format` ← `Format`
- **Returns**: `ApiResponseMarketPositionArray`
- **Error**: `ApiException<GetHip3AllPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3AllPositionsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3AllPositionsRequest.cs` |
| `Format` | `src/Xarchive0/Models/Enums/Format.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionArray` | `src/Xarchive0/Models/ApiResponseMarketPositionArray.cs` |
| `GetHip3AllPositionsError` | `src/Xarchive0/Errors/GetHip3AllPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3MarketPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3MarketPositions(GetHip3MarketPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `hour` ← `Hour`, `side` ← `Side`, `min_value` ← `MinValue`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseMarketPositionArray`
- **Error**: `ApiException<GetHip3MarketPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3MarketPositionsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3MarketPositionsRequest.cs` |
| `Side0XarchiveHip3BuilderPerpsPositionsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3BuilderPerpsPositionsApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionArray` | `src/Xarchive0/Models/ApiResponseMarketPositionArray.cs` |
| `GetHip3MarketPositionsError` | `src/Xarchive0/Errors/GetHip3MarketPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3MarketPositionsSummary

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3MarketPositionsSummary(GetHip3MarketPositionsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseMarketPositionsSummaryArray`
- **Error**: `ApiException<GetHip3MarketPositionsSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3MarketPositionsSummaryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3MarketPositionsSummaryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseMarketPositionsSummaryArray` | `src/Xarchive0/Models/ApiResponseMarketPositionsSummaryArray.cs` |
| `GetHip3MarketPositionsSummaryError` | `src/Xarchive0/Errors/GetHip3MarketPositionsSummaryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3WalletAccount

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3WalletAccount(GetHip3WalletAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `dex` ← `Dex`
- **Returns**: `ApiResponseAccountSummaryArray`
- **Error**: `ApiException<GetHip3WalletAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3WalletAccountRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletAccountRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseAccountSummaryArray` | `src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs` |
| `GetHip3WalletAccountError` | `src/Xarchive0/Errors/GetHip3WalletAccountError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3WalletAccountHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3WalletAccountHistory(GetHip3WalletAccountHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `dex` ← `Dex`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseAccountSummaryArray`
- **Error**: `ApiException<GetHip3WalletAccountHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3WalletAccountHistoryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletAccountHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseAccountSummaryArray` | `src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs` |
| `GetHip3WalletAccountHistoryError` | `src/Xarchive0/Errors/GetHip3WalletAccountHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3WalletFunding

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3WalletFunding(GetHip3WalletFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `dex` ← `Dex`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseFundingPaymentArray`
- **Error**: `ApiException<GetHip3WalletFundingError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3WalletFundingRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletFundingRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseFundingPaymentArray` | `src/Xarchive0/Models/ApiResponseFundingPaymentArray.cs` |
| `GetHip3WalletFundingError` | `src/Xarchive0/Errors/GetHip3WalletFundingError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3WalletPositionChanges

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3WalletPositionChanges(GetHip3WalletPositionChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `dex` ← `Dex`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePositionChangeArray`
- **Error**: `ApiException<GetHip3WalletPositionChangesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3WalletPositionChangesRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletPositionChangesRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePositionChangeArray` | `src/Xarchive0/Models/ApiResponsePositionChangeArray.cs` |
| `GetHip3WalletPositionChangesError` | `src/Xarchive0/Errors/GetHip3WalletPositionChangesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3WalletPositions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3WalletPositions(GetHip3WalletPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`, `symbol` ← `Symbol`, `dex` ← `Dex`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponseWalletPositions`
- **Error**: `ApiException<GetHip3WalletPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3WalletPositionsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletPositionsRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWalletPositions` | `src/Xarchive0/Models/ApiResponseWalletPositions.cs` |
| `GetHip3WalletPositionsError` | `src/Xarchive0/Errors/GetHip3WalletPositionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3WalletPositionsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3WalletPositionsHistory(GetHip3WalletPositionsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `symbol` ← `Symbol`, `dex` ← `Dex`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiResponsePositionArray`
- **Error**: `ApiException<GetHip3WalletPositionsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3WalletPositionsHistoryRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletPositionsHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePositionArray` | `src/Xarchive0/Models/ApiResponsePositionArray.cs` |
| `GetHip3WalletPositionsHistoryError` | `src/Xarchive0/Errors/GetHip3WalletPositionsHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

