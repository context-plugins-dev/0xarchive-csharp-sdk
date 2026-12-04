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
using Xarchive0.Requests.WebhooksPreviews;

namespace Xarchive0.Api;

/// <summary>
/// Evaluate a would-be subscription against history before creating it. Nothing is stored and no delivery is sent. Available on every plan, including Free.
/// </summary>
public sealed class WebhooksPreviews
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksPreviews(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Dry-run a webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookDryRun"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DryRunWebhookSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Which occurrences in the last <c>lookback_s</c> seconds would this configuration have delivered? The configuration is validated and normalised exactly as a create, then evaluated against recent history. Nothing is stored and no delivery is sent. Available for <c>account.fill</c>, <c>account.transfer</c> and <c>market.liquidation</c>; another type is refused with the list of the ones that work. An address scoped type needs at least one watched wallet to report on. Authenticate with an API key or a signed-in dashboard session. Available on every plan, including Free, and metered like the market data it returns. At most six estimates and dry-runs a minute per account, shared between the two.
    /// </remarks>
    public Task<ApiResponseWebhookDryRun> DryRunWebhookSubscription(DryRunWebhookSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/subscriptions/dry-run"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiResponseWebhookDryRun>(),
            DryRunWebhookSubscriptionError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Estimate a webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookEstimate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EstimateWebhookSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// How often would this configuration have fired over the last <c>lookback_days</c>? Returns the total, a count per day of the window, the median and busiest day, the distribution of the event's primary metric, a ladder of what the daily rate would be at other thresholds, and a sample of real matches, so a threshold can be chosen against history rather than guessed. The configuration is validated and normalised exactly as a create. Nothing is stored and no delivery is sent. Available for <c>account.fill</c>, <c>account.transfer</c>, <c>account.liquidated</c>, <c>market.liquidation</c>, <c>market.pga_payment</c>, <c>hip4.settlement</c>, <c>market.liquidation_burst</c>, <c>market.oi_delta</c>, <c>oracle.jump</c> and <c>market.funding_flip</c>; another type is refused with the list of the ones that work. An address scoped type needs at least one watched wallet to report on. Authenticate with an API key or a signed-in dashboard session. Available on every plan, including Free, and metered like the market data it returns. At most six estimates and dry-runs a minute per account, shared between the two.
    /// </remarks>
    public Task<ApiResponseWebhookEstimate> EstimateWebhookSubscription(EstimateWebhookSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/subscriptions/estimate"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiResponseWebhookEstimate>(),
            EstimateWebhookSubscriptionError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
