<!-- Generated file — do not edit; regenerated with the SDK. -->

# HyperliquidOpenInterest — operations

Accessor: `client.HyperliquidOpenInterest` · Source: `src/Xarchive0/Api/HyperliquidOpenInterest.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrentHyperliquidOpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetCurrentHyperliquidOpenInterest(GetCurrentHyperliquidOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseOpenInterest`
- **Error**: `ApiException<GetCurrentHyperliquidOpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrentHyperliquidOpenInterestRequest` | `src/Xarchive0/Requests/HyperliquidOpenInterest/GetCurrentHyperliquidOpenInterestRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOpenInterest` | `src/Xarchive0/Models/ApiResponseOpenInterest.cs` |
| `GetCurrentHyperliquidOpenInterestError` | `src/Xarchive0/Errors/GetCurrentHyperliquidOpenInterestError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHyperliquidOpenInterest

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHyperliquidOpenInterest(GetHyperliquidOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `interval` ← `Interval`
- **Returns**: `ApiResponseOpenInterestArray`
- **Error**: `ApiException<GetHyperliquidOpenInterestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHyperliquidOpenInterestRequest` | `src/Xarchive0/Requests/HyperliquidOpenInterest/GetHyperliquidOpenInterestRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Interval` | `src/Xarchive0/Models/Enums/Interval.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseOpenInterestArray` | `src/Xarchive0/Models/ApiResponseOpenInterestArray.cs` |
| `GetHyperliquidOpenInterestError` | `src/Xarchive0/Errors/GetHyperliquidOpenInterestError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

