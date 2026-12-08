<!-- Generated file — do not edit; regenerated with the SDK. -->

# Hip3BuilderPerpsOracle — operations

Accessor: `client.Hip3BuilderPerpsOracle` · Source: `src/Xarchive0/Api/Hip3BuilderPerpsOracle.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHip3OracleDiscoveryBounds

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3OracleDiscoveryBounds(GetHip3OracleDiscoveryBoundsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseHip3OracleDiscoveryBounds`
- **Error**: `ApiException<GetHip3OracleDiscoveryBoundsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3OracleDiscoveryBoundsRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOracle/GetHip3OracleDiscoveryBoundsRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip3OracleDiscoveryBounds` | `src/Xarchive0/Models/ApiResponseHip3OracleDiscoveryBounds.cs` |
| `GetHip3OracleDiscoveryBoundsError` | `src/Xarchive0/Errors/GetHip3OracleDiscoveryBoundsError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### GetHip3OracleExternalPrice

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetHip3OracleExternalPrice(GetHip3OracleExternalPriceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Returns**: `ApiResponseHip3OracleExternalPrice`
- **Error**: `ApiException<GetHip3OracleExternalPriceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHip3OracleExternalPriceRequest` | `src/Xarchive0/Requests/Hip3BuilderPerpsOracle/GetHip3OracleExternalPriceRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `ApiResponseHip3OracleExternalPrice` | `src/Xarchive0/Models/ApiResponseHip3OracleExternalPrice.cs` |
| `GetHip3OracleExternalPriceError` | `src/Xarchive0/Errors/GetHip3OracleExternalPriceError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

