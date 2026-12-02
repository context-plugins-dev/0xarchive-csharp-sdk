<!-- Generated file — do not edit; regenerated with the SDK. -->

# SystemApi — operations

Accessor: `client.SystemApi` · Source: `src/Xarchive0/Api/SystemApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetPublicCoverageStatus

- **Signature**: `GetPublicCoverageStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CoverageResponse`
- **Error**: `ApiException<GetPublicCoverageStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CoverageResponse` | `src/Xarchive0/Models/CoverageResponse.cs` |
| `GetPublicCoverageStatusError` | `src/Xarchive0/Errors/GetPublicCoverageStatusError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### GetPublicStats

- **Signature**: `GetPublicStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StatsResponse`
- **Error**: `ApiException<GetPublicStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StatsResponse` | `src/Xarchive0/Models/StatsResponse.cs` |
| `GetPublicStatsError` | `src/Xarchive0/Errors/GetPublicStatsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### HealthCheck

- **Signature**: `HealthCheck(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `HealthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `HealthResponse` | `src/Xarchive0/Models/HealthResponse.cs` |

### ListSymbols

- **Signature**: `ListSymbols(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SymbolsResponse`
- **Error**: `ApiException<ListSymbolsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SymbolsResponse` | `src/Xarchive0/Models/SymbolsResponse.cs` |
| `ListSymbolsError` | `src/Xarchive0/Errors/ListSymbolsError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

