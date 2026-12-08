<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataQuality — operations

Accessor: `client.DataQuality` · Source: `src/Xarchive0/Api/DataQuality.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetDataQualityCoverage

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetDataQualityCoverage(GetDataQualityCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `V1DataQualityCoverageResponse`
- **Error**: `ApiException<GetDataQualityCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataQualityCoverageRequest` | `src/Xarchive0/Requests/DataQuality/GetDataQualityCoverageRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1DataQualityCoverageResponse` | `src/Xarchive0/Models/AnyOf/V1DataQualityCoverageResponse.cs` |
| `GetDataQualityCoverageError` | `src/Xarchive0/Errors/GetDataQualityCoverageError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetDataQualityStatus

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetDataQualityStatus(GetDataQualityStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `V1DataQualityStatusResponse`
- **Error**: `ApiException<GetDataQualityStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataQualityStatusRequest` | `src/Xarchive0/Requests/DataQuality/GetDataQualityStatusRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1DataQualityStatusResponse` | `src/Xarchive0/Models/AnyOf/V1DataQualityStatusResponse.cs` |
| `GetDataQualityStatusError` | `src/Xarchive0/Errors/GetDataQualityStatusError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetExchangeCoverage

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetExchangeCoverage(GetExchangeCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Exchange`
- **Returns**: `V1DataQualityCoverageResponseGetExchangeCoverage`
- **Error**: `ApiException<GetExchangeCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetExchangeCoverageRequest` | `src/Xarchive0/Requests/DataQuality/GetExchangeCoverageRequest.cs` |
| `Exchange` | `src/Xarchive0/Models/Enums/Exchange.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1DataQualityCoverageResponseGetExchangeCoverage` | `src/Xarchive0/Models/AnyOf/V1DataQualityCoverageResponseGetExchangeCoverage.cs` |
| `GetExchangeCoverageError` | `src/Xarchive0/Errors/GetExchangeCoverageError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetIncident

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetIncident(GetIncidentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `V1DataQualityIncidentsResponseGetIncident`
- **Error**: `ApiException<GetIncidentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIncidentRequest` | `src/Xarchive0/Requests/DataQuality/GetIncidentRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1DataQualityIncidentsResponseGetIncident` | `src/Xarchive0/Models/AnyOf/V1DataQualityIncidentsResponseGetIncident.cs` |
| `GetIncidentError` | `src/Xarchive0/Errors/GetIncidentError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetLatencyMetrics

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLatencyMetrics(GetLatencyMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `V1DataQualityLatencyResponse`
- **Error**: `ApiException<GetLatencyMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLatencyMetricsRequest` | `src/Xarchive0/Requests/DataQuality/GetLatencyMetricsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1DataQualityLatencyResponse` | `src/Xarchive0/Models/AnyOf/V1DataQualityLatencyResponse.cs` |
| `GetLatencyMetricsError` | `src/Xarchive0/Errors/GetLatencyMetricsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetPositionsFreshness

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetPositionsFreshness(GetPositionsFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiResponsePositionsFreshnessArray`
- **Error**: `ApiException<GetPositionsFreshnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPositionsFreshnessRequest` | `src/Xarchive0/Requests/DataQuality/GetPositionsFreshnessRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponsePositionsFreshnessArray` | `src/Xarchive0/Models/ApiResponsePositionsFreshnessArray.cs` |
| `GetPositionsFreshnessError` | `src/Xarchive0/Errors/GetPositionsFreshnessError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetSlaMetrics

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetSlaMetrics(GetSlaMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `year` ← `Year`, `month` ← `Month`
- **Returns**: `V1DataQualitySlaResponse`
- **Error**: `ApiException<GetSlaMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSlaMetricsRequest` | `src/Xarchive0/Requests/DataQuality/GetSlaMetricsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1DataQualitySlaResponse` | `src/Xarchive0/Models/AnyOf/V1DataQualitySlaResponse.cs` |
| `GetSlaMetricsError` | `src/Xarchive0/Errors/GetSlaMetricsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetSymbolCoverage

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetSymbolCoverage(GetSymbolCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Exchange`, `Symbol`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `V1DataQualityCoverageResponseGetSymbolCoverage`
- **Error**: `ApiException<GetSymbolCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSymbolCoverageRequest` | `src/Xarchive0/Requests/DataQuality/GetSymbolCoverageRequest.cs` |
| `Exchange` | `src/Xarchive0/Models/Enums/Exchange.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1DataQualityCoverageResponseGetSymbolCoverage` | `src/Xarchive0/Models/AnyOf/V1DataQualityCoverageResponseGetSymbolCoverage.cs` |
| `GetSymbolCoverageError` | `src/Xarchive0/Errors/GetSymbolCoverageError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### ListIncidents

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListIncidents(ListIncidentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `exchange` ← `Exchange`, `since` ← `Since`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `V1DataQualityIncidentsResponse`
- **Error**: `ApiException<ListIncidentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIncidentsRequest` | `src/Xarchive0/Requests/DataQuality/ListIncidentsRequest.cs` |
| `StatusOpen` | `src/Xarchive0/Models/Enums/StatusOpen.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `V1DataQualityIncidentsResponse` | `src/Xarchive0/Models/AnyOf/V1DataQualityIncidentsResponse.cs` |
| `ListIncidentsError` | `src/Xarchive0/Errors/ListIncidentsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

