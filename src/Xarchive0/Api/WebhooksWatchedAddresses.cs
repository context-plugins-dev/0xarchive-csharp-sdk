using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xarchive0.Core;
using Xarchive0.Core.Exceptions;
using Xarchive0.Core.Models;
using Xarchive0.Core.Request;
using Xarchive0.Core.Response;
using Xarchive0.Errors;
using Xarchive0.Models;
using Xarchive0.Requests.WebhooksWatchedAddresses;

namespace Xarchive0.Api;

/// <summary>
/// Wallets that address scoped event types report on. Only a wallet on this list may be named in a subscription configuration.
/// </summary>
public sealed class WebhooksWatchedAddresses
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksWatchedAddresses(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add a watched wallet address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookWatchedAddress"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddWebhookWatchedAddressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a wallet so address scoped event types can report on it. Adding a wallet that is already watched changes nothing and does not count against the cap again. Hyperliquid bridge system addresses are refused, because such an address is a counterparty to every bridge movement of its token rather than an account. A plan without webhook delivery, or one already at its watched wallet cap, is refused with the reason and the way forward. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookWatchedAddress> AddWebhookWatchedAddress(AddWebhookWatchedAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/addresses"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiResponseWebhookWatchedAddress>(),
            AddWebhookWatchedAddressError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a watched wallet address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookAck"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWebhookWatchedAddressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stop watching a wallet. Subscriptions that named it keep their stored configuration, so remove the address from those rules too if you no longer want them to reference it. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookAck> DeleteWebhookWatchedAddress(DeleteWebhookWatchedAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/addresses/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookAck>(),
            DeleteWebhookWatchedAddressError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List watched wallet addresses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookWatchedAddressArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWebhookWatchedAddressesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The wallets address scoped event types report on, with the number of wallets this plan allows. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookWatchedAddressArray> ListWebhookWatchedAddresses(ListWebhookWatchedAddressesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/addresses"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookWatchedAddressArray>(),
            ListWebhookWatchedAddressesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
