<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataQuality — operations

Accessor: `client.DataQuality` · Source: `src/Xarchive0/Api/DataQuality.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetDataQualityCoverage

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetDataQualityCoverage(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CoverageResponse`
- **Error**: `ApiException<GetDataQualityCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CoverageResponse` | `src/Xarchive0/Models/CoverageResponse.cs` |
| `GetDataQualityCoverageError` | `src/Xarchive0/Errors/GetDataQualityCoverageError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetDataQualityStatus

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetDataQualityStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StatusResponse`
- **Error**: `ApiException<GetDataQualityStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StatusResponse` | `src/Xarchive0/Models/StatusResponse.cs` |
| `GetDataQualityStatusError` | `src/Xarchive0/Errors/GetDataQualityStatusError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetExchangeCoverage

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetExchangeCoverage(GetExchangeCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Exchange`
- **Returns**: `ExchangeCoverageResponse`
- **Error**: `ApiException<GetExchangeCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetExchangeCoverageRequest` | `src/Xarchive0/Requests/DataQuality/GetExchangeCoverageRequest.cs` |
| `Exchange` | `src/Xarchive0/Models/Enums/Exchange.cs` |
| `ExchangeCoverageResponse` | `src/Xarchive0/Models/ExchangeCoverageResponse.cs` |
| `GetExchangeCoverageError` | `src/Xarchive0/Errors/GetExchangeCoverageError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetIncident

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetIncident(GetIncidentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Incident`
- **Error**: `ApiException<GetIncidentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIncidentRequest` | `src/Xarchive0/Requests/DataQuality/GetIncidentRequest.cs` |
| `Incident` | `src/Xarchive0/Models/Incident.cs` |
| `GetIncidentError` | `src/Xarchive0/Errors/GetIncidentError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetLatencyMetrics

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetLatencyMetrics(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `LatencyResponse`
- **Error**: `ApiException<GetLatencyMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LatencyResponse` | `src/Xarchive0/Models/LatencyResponse.cs` |
| `GetLatencyMetricsError` | `src/Xarchive0/Errors/GetLatencyMetricsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetSlaMetrics

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetSlaMetrics(GetSlaMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `year` ← `Year`, `month` ← `Month`
- **Returns**: `SlaResponse`
- **Error**: `ApiException<GetSlaMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSlaMetricsRequest` | `src/Xarchive0/Requests/DataQuality/GetSlaMetricsRequest.cs` |
| `SlaResponse` | `src/Xarchive0/Models/SlaResponse.cs` |
| `GetSlaMetricsError` | `src/Xarchive0/Errors/GetSlaMetricsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetSymbolCoverage

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetSymbolCoverage(GetSymbolCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Exchange`, `Symbol`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `SymbolCoverageResponse`
- **Error**: `ApiException<GetSymbolCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSymbolCoverageRequest` | `src/Xarchive0/Requests/DataQuality/GetSymbolCoverageRequest.cs` |
| `Exchange` | `src/Xarchive0/Models/Enums/Exchange.cs` |
| `SymbolCoverageResponse` | `src/Xarchive0/Models/SymbolCoverageResponse.cs` |
| `GetSymbolCoverageError` | `src/Xarchive0/Errors/GetSymbolCoverageError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### ListIncidents

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListIncidents(ListIncidentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `exchange` ← `Exchange`, `since` ← `Since`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IncidentsResponse`
- **Error**: `ApiException<ListIncidentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIncidentsRequest` | `src/Xarchive0/Requests/DataQuality/ListIncidentsRequest.cs` |
| `StatusOpen` | `src/Xarchive0/Models/Enums/StatusOpen.cs` |
| `IncidentsResponse` | `src/Xarchive0/Models/IncidentsResponse.cs` |
| `ListIncidentsError` | `src/Xarchive0/Errors/ListIncidentsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

