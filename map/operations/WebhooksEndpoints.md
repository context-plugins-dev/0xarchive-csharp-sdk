<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksEndpoints — operations

Accessor: `client.WebhooksEndpoints` · Source: `src/Xarchive0/Api/WebhooksEndpoints.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWebhookEndpoint

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `CreateWebhookEndpoint(CreateWebhookEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiResponseWebhookEndpointCreated`
- **Error**: `ApiException<CreateWebhookEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWebhookEndpointRequest` | `src/Xarchive0/Requests/WebhooksEndpoints/CreateWebhookEndpointRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `WebhookEndpointCreateRequest` | `src/Xarchive0/Models/WebhookEndpointCreateRequest.cs` |
| `ApiResponseWebhookEndpointCreated` | `src/Xarchive0/Models/ApiResponseWebhookEndpointCreated.cs` |
| `CreateWebhookEndpointError` | `src/Xarchive0/Errors/CreateWebhookEndpointError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### DeleteWebhookEndpoint

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `DeleteWebhookEndpoint(DeleteWebhookEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiResponseWebhookAck`
- **Error**: `ApiException<DeleteWebhookEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWebhookEndpointRequest` | `src/Xarchive0/Requests/WebhooksEndpoints/DeleteWebhookEndpointRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookAck` | `src/Xarchive0/Models/ApiResponseWebhookAck.cs` |
| `DeleteWebhookEndpointError` | `src/Xarchive0/Errors/DeleteWebhookEndpointError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### EnableWebhookEndpoint

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `EnableWebhookEndpoint(EnableWebhookEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiResponseWebhookAck`
- **Error**: `ApiException<EnableWebhookEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableWebhookEndpointRequest` | `src/Xarchive0/Requests/WebhooksEndpoints/EnableWebhookEndpointRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookAck` | `src/Xarchive0/Models/ApiResponseWebhookAck.cs` |
| `EnableWebhookEndpointError` | `src/Xarchive0/Errors/EnableWebhookEndpointError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListWebhookEndpoints

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListWebhookEndpoints(ListWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseWebhookEndpointArray`
- **Error**: `ApiException<ListWebhookEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhookEndpointsRequest` | `src/Xarchive0/Requests/WebhooksEndpoints/ListWebhookEndpointsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookEndpointArray` | `src/Xarchive0/Models/ApiResponseWebhookEndpointArray.cs` |
| `ListWebhookEndpointsError` | `src/Xarchive0/Errors/ListWebhookEndpointsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### RotateWebhookEndpointSecret

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `RotateWebhookEndpointSecret(RotateWebhookEndpointSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiResponseWebhookEndpointSecret`
- **Error**: `ApiException<RotateWebhookEndpointSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RotateWebhookEndpointSecretRequest` | `src/Xarchive0/Requests/WebhooksEndpoints/RotateWebhookEndpointSecretRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookEndpointSecret` | `src/Xarchive0/Models/ApiResponseWebhookEndpointSecret.cs` |
| `RotateWebhookEndpointSecretError` | `src/Xarchive0/Errors/RotateWebhookEndpointSecretError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### TestWebhookEndpoint

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `TestWebhookEndpoint(TestWebhookEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiResponseWebhookDeliveryQueued`
- **Error**: `ApiException<TestWebhookEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestWebhookEndpointRequest` | `src/Xarchive0/Requests/WebhooksEndpoints/TestWebhookEndpointRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookDeliveryQueued` | `src/Xarchive0/Models/ApiResponseWebhookDeliveryQueued.cs` |
| `TestWebhookEndpointError` | `src/Xarchive0/Errors/TestWebhookEndpointError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

