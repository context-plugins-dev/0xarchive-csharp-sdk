using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xarchive0.Core;
using Xarchive0.Core.Authentication;
using Xarchive0.Core.Exceptions;
using Xarchive0.Core.Models;
using Xarchive0.Core.Request;
using Xarchive0.Core.Response;
using Xarchive0.Errors;
using Xarchive0.Models;
using Xarchive0.Requests.Web3Authentication;

namespace Xarchive0.Api;

/// <summary>
/// SIWE authentication for existing wallet accounts and autonomous paid wallet access via x402. Standard Free accounts are created through the browser signup flow.
/// </summary>
public sealed class Web3Authentication
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Web3Authentication(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get SIWE challenge message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Web3ChallengeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="Web3ChallengeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a single-use SIWE (Sign-In with Ethereum) challenge message for existing-wallet sign-in, wallet key management, or paid x402 access. The nonce expires after 10 minutes. A challenge does not create a Free account.
    /// </remarks>
    public Task<Web3ChallengeResponse> Web3Challenge(Web3ChallengeOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/auth/web3/challenge"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Web3ChallengeResponse>(),
            Web3ChallengeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List API keys for wallet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Web3KeysResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="Web3ListKeysError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all API keys belonging to the authenticated wallet. Requires a fresh SIWE challenge signed with <c>personal_sign</c> (EIP-191).
    /// </remarks>
    public Task<Web3KeysResponse> Web3ListKeys(Web3ListKeysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/web3/keys"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Web3KeysResponse>(),
            Web3ListKeysError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke an API key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Web3RevokeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="Web3RevokeKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revoke a specific API key by its ID. Requires a fresh SIWE challenge signed with <c>personal_sign</c> (EIP-191).
    /// </remarks>
    public Task<Web3RevokeResponse> Web3RevokeKey(Web3RevokeKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/web3/keys/revoke"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Web3RevokeResponse>(),
            Web3RevokeKeyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Wallet free signup retired
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="Web3SignupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compatibility tombstone for the retired wallet-only Free signup flow. This endpoint never creates an account or API key and always returns HTTP 410 with <c>wallet_free_signup_retired</c>. Create a standard Free account at https://0xarchive.io/signup, or use <c>/v1/web3/subscribe</c> for paid wallet access.
    /// </remarks>
    public Task Web3Signup(Web3SignupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/web3/signup"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            Web3SignupError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Build or Pro access via x402 USDC payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Web3SubscribeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="Web3SubscribeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// x402-protected endpoint for purchasing 30-day Build or Pro access with USDC on Base. Unknown wallets receive an account and API key only after successful payment settlement. Existing disabled wallets are rejected before facilitator verification or settlement.
    /// <para>
    /// <b>Flow:</b>
    /// 1. POST with <c>{ "tier": "build" }</c> (no payment header) → Server returns 402 with payment details (amount, pay_to address, network)
    /// 2. Sign an EIP-712 <c>TransferWithAuthorization</c> (EIP-3009) on USDC Base for the specified amount
    /// 3. Build x402 v2 payment payload, base64-encode it, and retry with <c>payment-signature</c> header
    /// 4. Server verifies and settles payment via the facilitator → grants access → returns API key
    /// </para>
    /// <para>
    /// No API key required. Payment establishes paid wallet access.
    /// </para>
    /// </remarks>
    public Task<Web3SubscribeResponse> Web3Subscribe(Web3SubscribeOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/web3/subscribe"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("payment-signature", request.PaymentSignature),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Web3SubscribeResponse>(),
            Web3SubscribeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify SIWE signature
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Web3AuthResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="Web3VerifyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verify a signed SIWE message for an existing active wallet account, consume the single-use nonce, and set auth cookies for browser/session flows. Unknown wallets receive HTTP 403 with <c>wallet_account_required</c>; verification never creates a Free account. Standard Free signup is available at https://0xarchive.io/signup and paid wallet access at <c>/v1/web3/subscribe</c>.
    /// </remarks>
    public Task<Web3AuthResponse> Web3Verify(Web3VerifyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/auth/web3/verify"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Web3AuthResponse>(),
            Web3VerifyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
