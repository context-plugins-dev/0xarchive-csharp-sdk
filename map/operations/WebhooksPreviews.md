<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksPreviews — operations

Accessor: `client.WebhooksPreviews` · Source: `src/Xarchive0/Api/WebhooksPreviews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DryRunWebhookSubscription

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `DryRunWebhookSubscription(DryRunWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiResponseWebhookDryRun`
- **Error**: `ApiException<DryRunWebhookSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429, 503, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DryRunWebhookSubscriptionRequest` | `src/Xarchive0/Requests/WebhooksPreviews/DryRunWebhookSubscriptionRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `WebhookDryRunRequest` | `src/Xarchive0/Models/WebhookDryRunRequest.cs` |
| `ApiResponseWebhookDryRun` | `src/Xarchive0/Models/ApiResponseWebhookDryRun.cs` |
| `DryRunWebhookSubscriptionError` | `src/Xarchive0/Errors/DryRunWebhookSubscriptionError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### EstimateWebhookSubscription

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `EstimateWebhookSubscription(EstimateWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiResponseWebhookEstimate`
- **Error**: `ApiException<EstimateWebhookSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EstimateWebhookSubscriptionRequest` | `src/Xarchive0/Requests/WebhooksPreviews/EstimateWebhookSubscriptionRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `WebhookEstimateRequest` | `src/Xarchive0/Models/WebhookEstimateRequest.cs` |
| `ApiResponseWebhookEstimate` | `src/Xarchive0/Models/ApiResponseWebhookEstimate.cs` |
| `EstimateWebhookSubscriptionError` | `src/Xarchive0/Errors/EstimateWebhookSubscriptionError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

