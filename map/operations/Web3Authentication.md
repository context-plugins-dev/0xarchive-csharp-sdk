<!-- Generated file — do not edit; regenerated with the SDK. -->

# Web3Authentication — operations

Accessor: `client.Web3Authentication` · Source: `src/Xarchive0/Api/Web3Authentication.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### Web3Challenge

- **Signature**: `Web3Challenge(Web3ChallengeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3ChallengeResponse`
- **Error**: `ApiException<Web3ChallengeError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3ChallengeOperationRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3ChallengeOperationRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `Web3ChallengeRequest` | `src/Xarchive0/Models/Web3ChallengeRequest.cs` |
| `Web3ChallengeResponse` | `src/Xarchive0/Models/Web3ChallengeResponse.cs` |
| `Web3ChallengeError` | `src/Xarchive0/Errors/Web3ChallengeError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### Web3ListKeys

- **Signature**: `Web3ListKeys(Web3ListKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3KeysResponse`
- **Error**: `ApiException<Web3ListKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3ListKeysRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3ListKeysRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `Web3KeysRequest` | `src/Xarchive0/Models/Web3KeysRequest.cs` |
| `Web3KeysResponse` | `src/Xarchive0/Models/Web3KeysResponse.cs` |
| `Web3ListKeysError` | `src/Xarchive0/Errors/Web3ListKeysError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### Web3RevokeKey

- **Signature**: `Web3RevokeKey(Web3RevokeKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3RevokeResponse`
- **Error**: `ApiException<Web3RevokeKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3RevokeKeyRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3RevokeKeyRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `Web3RevokeRequest` | `src/Xarchive0/Models/Web3RevokeRequest.cs` |
| `Web3RevokeResponse` | `src/Xarchive0/Models/Web3RevokeResponse.cs` |
| `Web3RevokeKeyError` | `src/Xarchive0/Errors/Web3RevokeKeyError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### Web3Signup

- **Signature**: `Web3Signup(Web3SignupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<Web3SignupError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [410] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3SignupRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3SignupRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `Web3SignupError` | `src/Xarchive0/Errors/Web3SignupError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### Web3Subscribe

- **Signature**: `Web3Subscribe(Web3SubscribeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3SubscribeResponse`
- **Error**: `ApiException<Web3SubscribeError>` — **Case A (typed)**
- **Error accessors**: `TryGetV1Web3Subscribe402ErrorWeb3Subscribe([NotNullWhen(true)] out V1Web3Subscribe402ErrorWeb3Subscribe? value)` [402] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3SubscribeOperationRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3SubscribeOperationRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `Web3SubscribeRequest` | `src/Xarchive0/Models/Web3SubscribeRequest.cs` |
| `Web3SubscribeResponse` | `src/Xarchive0/Models/Web3SubscribeResponse.cs` |
| `Web3SubscribeError` | `src/Xarchive0/Errors/Web3SubscribeError.cs` |
| `V1Web3Subscribe402ErrorWeb3Subscribe` | `src/Xarchive0/Models/V1Web3Subscribe402ErrorWeb3Subscribe.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

### Web3Verify

- **Signature**: `Web3Verify(Web3VerifyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3AuthResponse`
- **Error**: `ApiException<Web3VerifyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3VerifyOperationRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3VerifyOperationRequest.cs` |
| `XArchiveVersion0` | `src/Xarchive0/Models/Enums/XArchiveVersion0.cs` |
| `Web3VerifyRequest` | `src/Xarchive0/Models/Web3VerifyRequest.cs` |
| `Web3AuthResponse` | `src/Xarchive0/Models/Web3AuthResponse.cs` |
| `Web3VerifyError` | `src/Xarchive0/Errors/Web3VerifyError.cs` |
| `ErrorResponseModel` | `src/Xarchive0/Models/ErrorResponseModel.cs` |

