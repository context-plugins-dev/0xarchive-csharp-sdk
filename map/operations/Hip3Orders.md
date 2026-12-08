<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3Orders — operations

Accessor: `client.Hip3Orders` · Source: `src/Xarchive0/Api/Hip3Orders.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3TriggerLevels

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3TriggerLevels(GetHip3TriggerLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`
- **Returns**: `ApiResponseTriggerLevels`
- **Error**: `ApiException<GetHip3TriggerLevelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3TriggerLevelsRequest` | `src/Xarchive0/Requests/Hip3Orders/GetHip3TriggerLevelsRequest.cs` |
| `Side0XarchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3LiquidationsApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTriggerLevels` | `src/Xarchive0/Models/ApiResponseTriggerLevels.cs` |
| `GetHip3TriggerLevelsError` | `src/Xarchive0/Errors/GetHip3TriggerLevelsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3TriggerLevelsHistory

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3TriggerLevelsHistory(GetHip3TriggerLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `cursor` ← `Cursor`, `limit` ← `Limit`, `summary` ← `Summary`, `range_pct` ← `RangePct`, `buckets` ← `Buckets`, `side` ← `Side`
- **Returns**: `ApiResponseTriggerLevelsHistory`
- **Error**: `ApiException<GetHip3TriggerLevelsHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3TriggerLevelsHistoryRequest` | `src/Xarchive0/Requests/Hip3Orders/GetHip3TriggerLevelsHistoryRequest.cs` |
| `TimeInput` | `src/Xarchive0/Models/AnyOf/TimeInput.cs` |
| `Side0XarchiveHip3LiquidationsApi` | `src/Xarchive0/Models/Enums/Side0XarchiveHip3LiquidationsApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseTriggerLevelsHistory` | `src/Xarchive0/Models/ApiResponseTriggerLevelsHistory.cs` |
| `GetHip3TriggerLevelsHistoryError` | `src/Xarchive0/Errors/GetHip3TriggerLevelsHistoryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

