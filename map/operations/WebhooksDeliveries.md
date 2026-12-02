<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksDeliveries — operations

Accessor: `client.WebhooksDeliveries` · Source: `src/Xarchive0/Api/WebhooksDeliveries.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListWebhookDeliveries

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListWebhookDeliveries(ListWebhookDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `limit` ← `Limit`
- **Returns**: `ApiResponseWebhookDeliveryArray`
- **Error**: `ApiException<ListWebhookDeliveriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhookDeliveriesRequest` | `src/Xarchive0/Requests/WebhooksDeliveries/ListWebhookDeliveriesRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookDeliveryArray` | `src/Xarchive0/Models/ApiResponseWebhookDeliveryArray.cs` |
| `ListWebhookDeliveriesError` | `src/Xarchive0/Errors/ListWebhookDeliveriesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### RedeliverWebhookDelivery

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `RedeliverWebhookDelivery(RedeliverWebhookDeliveryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiResponseWebhookRedelivery`
- **Error**: `ApiException<RedeliverWebhookDeliveryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RedeliverWebhookDeliveryRequest` | `src/Xarchive0/Requests/WebhooksDeliveries/RedeliverWebhookDeliveryRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseWebhookRedelivery` | `src/Xarchive0/Models/ApiResponseWebhookRedelivery.cs` |
| `RedeliverWebhookDeliveryError` | `src/Xarchive0/Errors/RedeliverWebhookDeliveryError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

