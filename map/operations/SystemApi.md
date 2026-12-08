<!-- Generated file — do not edit; regenerated with the SDK. -->

# SystemApi — operations

Accessor: `client.SystemApi` · Source: `src/Xarchive0/Api/SystemApi.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetPublicCoverageStatus

- **Signature**: `GetPublicCoverageStatus(GetPublicCoverageStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `V1StatusCoverageResponse`
- **Error**: `ApiException<GetPublicCoverageStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPublicCoverageStatusRequest` | `src/Xarchive0/Requests/SystemApi/GetPublicCoverageStatusRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1StatusCoverageResponse` | `src/Xarchive0/Models/AnyOf/V1StatusCoverageResponse.cs` |
| `GetPublicCoverageStatusError` | `src/Xarchive0/Errors/GetPublicCoverageStatusError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetPublicIncident

- **Signature**: `GetPublicIncident(GetPublicIncidentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `V1StatusIncidentsResponseGetPublicIncident`
- **Error**: `ApiException<GetPublicIncidentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPublicIncidentRequest` | `src/Xarchive0/Requests/SystemApi/GetPublicIncidentRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1StatusIncidentsResponseGetPublicIncident` | `src/Xarchive0/Models/V1StatusIncidentsResponseGetPublicIncident.cs` |
| `GetPublicIncidentError` | `src/Xarchive0/Errors/GetPublicIncidentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetPublicStats

- **Signature**: `GetPublicStats(GetPublicStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StatsResponse`
- **Error**: `ApiException<GetPublicStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPublicStatsRequest` | `src/Xarchive0/Requests/SystemApi/GetPublicStatsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `StatsResponse` | `src/Xarchive0/Models/StatsResponse.cs` |
| `GetPublicStatsError` | `src/Xarchive0/Errors/GetPublicStatsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### HealthCheck

- **Signature**: `HealthCheck(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `HealthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `HealthResponse` | `src/Xarchive0/Models/HealthResponse.cs` |

### ListCapabilities

- **Signature**: `ListCapabilities(ListCapabilitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponseCapabilityArray`
- **Error**: `ApiException<ListCapabilitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCapabilitiesRequest` | `src/Xarchive0/Requests/SystemApi/ListCapabilitiesRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseCapabilityArray` | `src/Xarchive0/Models/ApiResponseCapabilityArray.cs` |
| `ListCapabilitiesError` | `src/Xarchive0/Errors/ListCapabilitiesError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListPublicIncidents

- **Signature**: `ListPublicIncidents(ListPublicIncidentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `limit` ← `Limit`
- **Returns**: `V1StatusIncidentsResponse`
- **Error**: `ApiException<ListPublicIncidentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPublicIncidentsRequest` | `src/Xarchive0/Requests/SystemApi/ListPublicIncidentsRequest.cs` |
| `StatusOpen` | `src/Xarchive0/Models/Enums/StatusOpen.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1StatusIncidentsResponse` | `src/Xarchive0/Models/V1StatusIncidentsResponse.cs` |
| `ListPublicIncidentsError` | `src/Xarchive0/Errors/ListPublicIncidentsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListSymbols

- **Signature**: `ListSymbols(ListSymbolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `exchange` ← `Exchange` (comma-separated)
- **Returns**: `V1SymbolsResponse`
- **Error**: `ApiException<ListSymbolsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSymbolsRequest` | `src/Xarchive0/Requests/SystemApi/ListSymbolsRequest.cs` |
| `Exchange0XarchiveSystemApi` | `src/Xarchive0/Models/Enums/Exchange0XarchiveSystemApi.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1SymbolsResponse` | `src/Xarchive0/Models/AnyOf/V1SymbolsResponse.cs` |
| `ListSymbolsError` | `src/Xarchive0/Errors/ListSymbolsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

