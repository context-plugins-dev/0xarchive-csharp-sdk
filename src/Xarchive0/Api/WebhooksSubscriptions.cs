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
using Xarchive0.Requests.WebhooksSubscriptions;

namespace Xarchive0.Api;

/// <summary>
/// Rules: one event type and one configuration delivered to one endpoint, including the pause state a rule carries and the routes that clear it.
/// </summary>
public sealed class WebhooksSubscriptions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksSubscriptions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookSubscription"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWebhookSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Subscribe an endpoint to an event type. The configuration is checked against the event type's catalog declaration before anything is stored, so an unknown key, an undeclared parameter, an out of range value or a condition on a metric the event does not carry is refused rather than quietly dropped. The endpoint must be one of yours. Addresses used in the configuration must already be on your watched list. A plan without webhook delivery, or one already at its subscription cap, is refused with the reason and the way forward. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookSubscription> CreateWebhookSubscription(CreateWebhookSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/subscriptions"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiResponseWebhookSubscription>(),
            CreateWebhookSubscriptionError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookAck"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWebhookSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a rule. Its endpoint and any other rule pointing at it are untouched. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookAck> DeleteWebhookSubscription(DeleteWebhookSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/subscriptions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookAck>(),
            DeleteWebhookSubscriptionError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook subscriptions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookSubscriptionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWebhookSubscriptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Your rules across every endpoint, with their configuration and their pause state. A paused rule also carries <c>pause_message</c>, which says why it is paused and what clears it. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookSubscriptionArray> ListWebhookSubscriptions(ListWebhookSubscriptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/subscriptions"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookSubscriptionArray>(),
            ListWebhookSubscriptionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume every paused subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookSubscriptionResumeAll"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResumeAllWebhookSubscriptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Put every paused rule on the account back into service in one call. The daily delivery limit is counted per account while the pause is written per rule, so one busy rule can pause all of them; this is how an account comes back without a call per rule. Nothing is buffered while a rule is paused, so the response hands back the window that was missed instead of replaying it. If nothing is paused, nothing changes and the response says so. If resuming would be undone within seconds, because the plan has no webhook delivery or today's budget is already spent, the request is refused with the reason rather than granted and reversed. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookSubscriptionResumeAll> ResumeAllWebhookSubscriptions(ResumeAllWebhookSubscriptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/subscriptions/resume"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookSubscriptionResumeAll>(),
            ResumeAllWebhookSubscriptionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume a paused subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookSubscriptionResume"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResumeWebhookSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Put one paused rule back into service. Nothing is buffered while a rule is paused, so the response hands back the window that was missed, how much of it was counted and what can be re-read from the REST routes, instead of replaying it. A rule that is already serving is left exactly as it is, with <c>gap</c> null. If resuming would be undone within seconds, because the plan has no webhook delivery or today's budget is already spent, the request is refused with the reason rather than granted and reversed. Your own on and off switch is never touched by a resume. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookSubscriptionResume> ResumeWebhookSubscription(ResumeWebhookSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/subscriptions/{id}/resume"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookSubscriptionResume>(),
            ResumeWebhookSubscriptionError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookSubscription"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWebhookSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Edit a rule in place. A configuration you send replaces the stored one and is validated exactly as it was at create; <c>enabled</c> switches the rule on or off without touching its configuration. A field you leave out is left alone. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookSubscription> UpdateWebhookSubscription(UpdateWebhookSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/subscriptions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiResponseWebhookSubscription>(),
            UpdateWebhookSubscriptionError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
