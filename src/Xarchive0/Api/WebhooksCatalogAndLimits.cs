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
using Xarchive0.Requests.WebhooksCatalogAndLimits;

namespace Xarchive0.Api;

/// <summary>
/// The served webhook event catalog and what a plan allows. Read these before creating anything: the catalog is what a subscription is validated against, and the limits report is read from the same place the caps are enforced from.
/// </summary>
public sealed class WebhooksCatalogAndLimits
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksCatalogAndLimits(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get webhook plan limits and usage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookLimits"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWebhookLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// What this plan allows for webhooks and what is currently in use: endpoints, subscriptions, watched wallets, today's delivery budget and how many subscriptions are paused. Free has no webhook delivery, so <c>included</c> is false and every cap is zero. Build allows 1 endpoint, 8 subscriptions, 2 watched wallets and 5,000 deliveries a day; Pro allows 4, 40, 15 and 50,000; Scale allows 12, 200, 50 and 500,000; Enterprise allows 100, 2,000, 250 and deliveries without a daily ceiling. The estimate and the dry-run stay available on every plan, so <c>preview_included</c> is always true. The delivery budget resets on its own and a paused subscription does not, which is why the paused count is reported here next to it. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookLimits> GetWebhookLimits(GetWebhookLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/limits"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookLimits>(),
            GetWebhookLimitsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook event types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookEventTypeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWebhookEventTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return the served event catalog: one declaration per event type, carrying its scope, covered venues, accepted filters, tunable parameters, the metrics conditions may be written against, the operator vocabulary for each metric type, and the smallest occurrence the type reports. Subscriptions are validated against these declarations, so this is the authority on what a configuration may contain. Types marked <c>live: false</c> are published but do not yet accept subscriptions. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookEventTypeArray> ListWebhookEventTypes(ListWebhookEventTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/event-types"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookEventTypeArray>(),
            ListWebhookEventTypesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
