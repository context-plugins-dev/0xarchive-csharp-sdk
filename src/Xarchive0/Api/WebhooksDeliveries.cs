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
using Xarchive0.Requests.WebhooksDeliveries;

namespace Xarchive0.Api;

/// <summary>
/// The delivery log for an endpoint, and repeating a delivery that has already been attempted.
/// </summary>
public sealed class WebhooksDeliveries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksDeliveries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List deliveries for an endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookDeliveryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWebhookDeliveriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The endpoint's delivery log, newest first, with the event payload as sent, the attempt count, the status your receiver returned and the timing of the last attempt. One event and one endpoint share a single record for their whole life, so a repeat delivery rewrites that record rather than adding another. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookDeliveryArray> ListWebhookDeliveries(ListWebhookDeliveriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/endpoints/{id}/deliveries"),
            [new TemplateParam("id", request.Id)],
            [new Param("limit", request.Limit)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookDeliveryArray>(),
            ListWebhookDeliveriesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send a past delivery again
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookRedelivery"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RedeliverWebhookDeliveryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Queue a delivery that has already been attempted for another attempt. The delivery and event identifiers are unchanged, so a receiver that already processed the event can deduplicate on the event identifier. The record is reset in place: the retry window and the attempt counter start again from now, and the previous attempt's status, error and timing are cleared, so the log entry then describes the repeat rather than the original failure. If the delivery's endpoint is switched off the request is refused rather than queued, because nothing would be sent. A repeat delivery is a real signed delivery, so it counts against today's delivery budget, and it is refused on a plan without webhook delivery or once that budget is spent. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookRedelivery> RedeliverWebhookDelivery(RedeliverWebhookDeliveryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/deliveries/{id}/redeliver"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookRedelivery>(),
            RedeliverWebhookDeliveryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
