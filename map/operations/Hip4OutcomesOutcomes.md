<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesOutcomes — operations

Accessor: `client.Hip4OutcomesOutcomes` · Source: `src/Xarchive0/Api/Hip4OutcomesOutcomes.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4Outcome

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Outcome(GetHip4OutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutcomeId`
- **Returns**: `ApiResponseHip4OutcomeAggregate`
- **Error**: `ApiException<GetHip4OutcomeError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4OutcomeRequest` | `src/Xarchive0/Requests/Hip4OutcomesOutcomes/GetHip4OutcomeRequest.cs` |
| `ApiResponseHip4OutcomeAggregate` | `src/Xarchive0/Models/ApiResponseHip4OutcomeAggregate.cs` |
| `GetHip4OutcomeError` | `src/Xarchive0/Errors/GetHip4OutcomeError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetHip4OutcomeBySlug

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4OutcomeBySlug(GetHip4OutcomeBySlugRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`
- **Returns**: `ApiResponseHip4OutcomeAggregate`
- **Error**: `ApiException<GetHip4OutcomeBySlugError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4OutcomeBySlugRequest` | `src/Xarchive0/Requests/Hip4OutcomesOutcomes/GetHip4OutcomeBySlugRequest.cs` |
| `ApiResponseHip4OutcomeAggregate` | `src/Xarchive0/Models/ApiResponseHip4OutcomeAggregate.cs` |
| `GetHip4OutcomeBySlugError` | `src/Xarchive0/Errors/GetHip4OutcomeBySlugError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### ListHip4Outcomes

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListHip4Outcomes(ListHip4OutcomesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `is_settled` ← `IsSettled`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseHip4OutcomeAggregateArray`
- **Error**: `ApiException<ListHip4OutcomesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHip4OutcomesRequest` | `src/Xarchive0/Requests/Hip4OutcomesOutcomes/ListHip4OutcomesRequest.cs` |
| `ApiResponseHip4OutcomeAggregateArray` | `src/Xarchive0/Models/ApiResponseHip4OutcomeAggregateArray.cs` |
| `ListHip4OutcomesError` | `src/Xarchive0/Errors/ListHip4OutcomesError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

