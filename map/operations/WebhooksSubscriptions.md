<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksSubscriptions — operations

Accessor: `client.WebhooksSubscriptions` · Source: `src/Xarchive0/Api/WebhooksSubscriptions.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWebhookSubscription

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `CreateWebhookSubscription(CreateWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiResponseWebhookSubscription`
- **Error**: `ApiException<CreateWebhookSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWebhookSubscriptionRequest` | `src/Xarchive0/Requests/WebhooksSubscriptions/CreateWebhookSubscriptionRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `WebhookSubscriptionCreateRequest` | `src/Xarchive0/Models/WebhookSubscriptionCreateRequest.cs` |
| `ApiResponseWebhookSubscription` | `src/Xarchive0/Models/ApiResponseWebhookSubscription.cs` |
| `CreateWebhookSubscriptionError` | `src/Xarchive0/Errors/CreateWebhookSubscriptionError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### DeleteWebhookSubscription

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `DeleteWebhookSubscription(DeleteWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiResponseWebhookAck`
- **Error**: `ApiException<DeleteWebhookSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWebhookSubscriptionRequest` | `src/Xarchive0/Requests/WebhooksSubscriptions/DeleteWebhookSubscriptionRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookAck` | `src/Xarchive0/Models/ApiResponseWebhookAck.cs` |
| `DeleteWebhookSubscriptionError` | `src/Xarchive0/Errors/DeleteWebhookSubscriptionError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListWebhookSubscriptions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListWebhookSubscriptions(ListWebhookSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseWebhookSubscriptionArray`
- **Error**: `ApiException<ListWebhookSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhookSubscriptionsRequest` | `src/Xarchive0/Requests/WebhooksSubscriptions/ListWebhookSubscriptionsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookSubscriptionArray` | `src/Xarchive0/Models/ApiResponseWebhookSubscriptionArray.cs` |
| `ListWebhookSubscriptionsError` | `src/Xarchive0/Errors/ListWebhookSubscriptionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ResumeAllWebhookSubscriptions

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ResumeAllWebhookSubscriptions(ResumeAllWebhookSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseWebhookSubscriptionResumeAll`
- **Error**: `ApiException<ResumeAllWebhookSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeAllWebhookSubscriptionsRequest` | `src/Xarchive0/Requests/WebhooksSubscriptions/ResumeAllWebhookSubscriptionsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookSubscriptionResumeAll` | `src/Xarchive0/Models/ApiResponseWebhookSubscriptionResumeAll.cs` |
| `ResumeAllWebhookSubscriptionsError` | `src/Xarchive0/Errors/ResumeAllWebhookSubscriptionsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ResumeWebhookSubscription

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ResumeWebhookSubscription(ResumeWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiResponseWebhookSubscriptionResume`
- **Error**: `ApiException<ResumeWebhookSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeWebhookSubscriptionRequest` | `src/Xarchive0/Requests/WebhooksSubscriptions/ResumeWebhookSubscriptionRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookSubscriptionResume` | `src/Xarchive0/Models/ApiResponseWebhookSubscriptionResume.cs` |
| `ResumeWebhookSubscriptionError` | `src/Xarchive0/Errors/ResumeWebhookSubscriptionError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### UpdateWebhookSubscription

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `UpdateWebhookSubscription(UpdateWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `ApiResponseWebhookSubscription`
- **Error**: `ApiException<UpdateWebhookSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWebhookSubscriptionRequest` | `src/Xarchive0/Requests/WebhooksSubscriptions/UpdateWebhookSubscriptionRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `WebhookSubscriptionUpdateRequest` | `src/Xarchive0/Models/WebhookSubscriptionUpdateRequest.cs` |
| `ApiResponseWebhookSubscription` | `src/Xarchive0/Models/ApiResponseWebhookSubscription.cs` |
| `UpdateWebhookSubscriptionError` | `src/Xarchive0/Errors/UpdateWebhookSubscriptionError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

