<!-- Generated file — do not edit; regenerated with the SDK. -->

# Web3Authentication — operations

Accessor: `client.Web3Authentication` · Source: `src/Xarchive0/Api/Web3Authentication.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### Web3Challenge

- **Signature**: `Web3Challenge(Web3ChallengeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3ChallengeResponse`
- **Error**: `ApiException<Web3ChallengeError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3ChallengeOperationRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3ChallengeOperationRequest.cs` |
| `Web3ChallengeRequest` | `src/Xarchive0/Models/Web3ChallengeRequest.cs` |
| `Web3ChallengeResponse` | `src/Xarchive0/Models/Web3ChallengeResponse.cs` |
| `Web3ChallengeError` | `src/Xarchive0/Errors/Web3ChallengeError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### Web3ListKeys

- **Signature**: `Web3ListKeys(Web3ListKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3KeysResponse`
- **Error**: `ApiException<Web3ListKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3ListKeysRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3ListKeysRequest.cs` |
| `Web3KeysRequest` | `src/Xarchive0/Models/Web3KeysRequest.cs` |
| `Web3KeysResponse` | `src/Xarchive0/Models/Web3KeysResponse.cs` |
| `Web3ListKeysError` | `src/Xarchive0/Errors/Web3ListKeysError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### Web3RevokeKey

- **Signature**: `Web3RevokeKey(Web3RevokeKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3RevokeResponse`
- **Error**: `ApiException<Web3RevokeKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3RevokeKeyRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3RevokeKeyRequest.cs` |
| `Web3RevokeRequest` | `src/Xarchive0/Models/Web3RevokeRequest.cs` |
| `Web3RevokeResponse` | `src/Xarchive0/Models/Web3RevokeResponse.cs` |
| `Web3RevokeKeyError` | `src/Xarchive0/Errors/Web3RevokeKeyError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### Web3Signup

- **Signature**: `Web3Signup(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<Web3SignupError>` — **Case A (typed)**
- **Error accessors**: `TryGetWeb3ErrorResponse([NotNullWhen(true)] out Web3ErrorResponse? value)` [410] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3SignupError` | `src/Xarchive0/Errors/Web3SignupError.cs` |
| `Web3ErrorResponse` | `src/Xarchive0/Models/Web3ErrorResponse.cs` |

### Web3Subscribe

- **Signature**: `Web3Subscribe(Web3SubscribeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3SubscribeResponse`
- **Error**: `ApiException<Web3SubscribeError>` — **Case A (typed)**
- **Error accessors**: `TryGetV1Web3Subscribe402ErrorWeb3Subscribe([NotNullWhen(true)] out V1Web3Subscribe402ErrorWeb3Subscribe? value)` [402] · `TryGetWeb3ErrorResponse([NotNullWhen(true)] out Web3ErrorResponse? value)` [403] · `TryGetError([NotNullWhen(true)] out Error? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3SubscribeOperationRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3SubscribeOperationRequest.cs` |
| `Web3SubscribeRequest` | `src/Xarchive0/Models/Web3SubscribeRequest.cs` |
| `Web3SubscribeResponse` | `src/Xarchive0/Models/Web3SubscribeResponse.cs` |
| `Web3SubscribeError` | `src/Xarchive0/Errors/Web3SubscribeError.cs` |
| `V1Web3Subscribe402ErrorWeb3Subscribe` | `src/Xarchive0/Models/V1Web3Subscribe402ErrorWeb3Subscribe.cs` |
| `Web3ErrorResponse` | `src/Xarchive0/Models/Web3ErrorResponse.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |

### Web3Verify

- **Signature**: `Web3Verify(Web3VerifyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Web3AuthResponse`
- **Error**: `ApiException<Web3VerifyError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetWeb3ErrorResponse([NotNullWhen(true)] out Web3ErrorResponse? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Web3VerifyOperationRequest` | `src/Xarchive0/Requests/Web3Authentication/Web3VerifyOperationRequest.cs` |
| `Web3VerifyRequest` | `src/Xarchive0/Models/Web3VerifyRequest.cs` |
| `Web3AuthResponse` | `src/Xarchive0/Models/Web3AuthResponse.cs` |
| `Web3VerifyError` | `src/Xarchive0/Errors/Web3VerifyError.cs` |
| `Error` | `src/Xarchive0/Models/Error.cs` |
| `Web3ErrorResponse` | `src/Xarchive0/Models/Web3ErrorResponse.cs` |

