<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksCatalogAndLimits — operations

Accessor: `client.WebhooksCatalogAndLimits` · Source: `src/Xarchive0/Api/WebhooksCatalogAndLimits.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetWebhookLimits

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetWebhookLimits(GetWebhookLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseWebhookLimits`
- **Error**: `ApiException<GetWebhookLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebhookLimitsRequest` | `src/Xarchive0/Requests/WebhooksCatalogAndLimits/GetWebhookLimitsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookLimits` | `src/Xarchive0/Models/ApiResponseWebhookLimits.cs` |
| `GetWebhookLimitsError` | `src/Xarchive0/Errors/GetWebhookLimitsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListWebhookEventTypes

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListWebhookEventTypes(ListWebhookEventTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseWebhookEventTypeArray`
- **Error**: `ApiException<ListWebhookEventTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhookEventTypesRequest` | `src/Xarchive0/Requests/WebhooksCatalogAndLimits/ListWebhookEventTypesRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookEventTypeArray` | `src/Xarchive0/Models/ApiResponseWebhookEventTypeArray.cs` |
| `ListWebhookEventTypesError` | `src/Xarchive0/Errors/ListWebhookEventTypesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

