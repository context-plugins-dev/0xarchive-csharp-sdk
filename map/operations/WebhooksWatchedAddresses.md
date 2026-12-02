<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksWatchedAddresses — operations

Accessor: `client.WebhooksWatchedAddresses` · Source: `src/Xarchive0/Api/WebhooksWatchedAddresses.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddWebhookWatchedAddress

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `AddWebhookWatchedAddress(AddWebhookWatchedAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiResponseWebhookWatchedAddress`
- **Error**: `ApiException<AddWebhookWatchedAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddWebhookWatchedAddressRequest` | `src/Xarchive0/Requests/WebhooksWatchedAddresses/AddWebhookWatchedAddressRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `WebhookWatchedAddressCreateRequest` | `src/Xarchive0/Models/WebhookWatchedAddressCreateRequest.cs` |
| `ApiResponseWebhookWatchedAddress` | `src/Xarchive0/Models/ApiResponseWebhookWatchedAddress.cs` |
| `AddWebhookWatchedAddressError` | `src/Xarchive0/Errors/AddWebhookWatchedAddressError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### DeleteWebhookWatchedAddress

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `DeleteWebhookWatchedAddress(DeleteWebhookWatchedAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiResponseWebhookAck`
- **Error**: `ApiException<DeleteWebhookWatchedAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWebhookWatchedAddressRequest` | `src/Xarchive0/Requests/WebhooksWatchedAddresses/DeleteWebhookWatchedAddressRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookAck` | `src/Xarchive0/Models/ApiResponseWebhookAck.cs` |
| `DeleteWebhookWatchedAddressError` | `src/Xarchive0/Errors/DeleteWebhookWatchedAddressError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListWebhookWatchedAddresses

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListWebhookWatchedAddresses(ListWebhookWatchedAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseWebhookWatchedAddressArray`
- **Error**: `ApiException<ListWebhookWatchedAddressesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhookWatchedAddressesRequest` | `src/Xarchive0/Requests/WebhooksWatchedAddresses/ListWebhookWatchedAddressesRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookWatchedAddressArray` | `src/Xarchive0/Models/ApiResponseWebhookWatchedAddressArray.cs` |
| `ListWebhookWatchedAddressesError` | `src/Xarchive0/Errors/ListWebhookWatchedAddressesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

