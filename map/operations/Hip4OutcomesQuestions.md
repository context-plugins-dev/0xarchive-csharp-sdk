<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip4OutcomesQuestions — operations

Accessor: `client.Hip4OutcomesQuestions` · Source: `src/Xarchive0/Api/Hip4OutcomesQuestions.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip4Question

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip4Question(GetHip4QuestionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QuestionId`
- **Returns**: `ApiResponseHip4Question`
- **Error**: `ApiException<GetHip4QuestionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip4QuestionRequest` | `src/Xarchive0/Requests/Hip4OutcomesQuestions/GetHip4QuestionRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip4Question` | `src/Xarchive0/Models/ApiResponseHip4Question.cs` |
| `GetHip4QuestionError` | `src/Xarchive0/Errors/GetHip4QuestionError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListHip4Questions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListHip4Questions(ListHip4QuestionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiResponseHip4QuestionArray`
- **Error**: `ApiException<ListHip4QuestionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHip4QuestionsRequest` | `src/Xarchive0/Requests/Hip4OutcomesQuestions/ListHip4QuestionsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip4QuestionArray` | `src/Xarchive0/Models/ApiResponseHip4QuestionArray.cs` |
| `ListHip4QuestionsError` | `src/Xarchive0/Errors/ListHip4QuestionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

