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
using Xarchive0.Requests.WebhooksEndpoints;

namespace Xarchive0.Api;

/// <summary>
/// Delivery destinations, their signing secrets and their health. A secret is returned when an endpoint is created and when it is rotated, and never on a list.
/// </summary>
public sealed class WebhooksEndpoints
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksEndpoints(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookEndpointCreated"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWebhookEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Register an HTTPS destination and get its signing secret. The secret is returned in this response and in a rotation, and nowhere else, so store it now. Destinations that resolve to a private or internal address are refused, at creation and again on every delivery. A plan without webhook delivery, or one already at its endpoint cap, is refused with the reason and the way forward. Authenticate with an API key or a signed-in dashboard session. Costs no credits. Deliveries are signed with the secret in the <c>0xa-signature</c> header (see the <c>delivery</c> callback).
    /// </remarks>
    public Task<ApiResponseWebhookEndpointCreated> CreateWebhookEndpoint(CreateWebhookEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/endpoints"),
            [],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiResponseWebhookEndpointCreated>(),
            CreateWebhookEndpointError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookAck"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWebhookEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a delivery destination and every subscription pointing at it. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookAck> DeleteWebhookEndpoint(DeleteWebhookEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookAck>(),
            DeleteWebhookEndpointError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookAck"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EnableWebhookEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Put an endpoint back into service after you switched it off, or after a long run of failed deliveries switched it off for you. Deliveries resume on the next matching event; nothing that happened while it was off is replayed. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookAck> EnableWebhookEndpoint(EnableWebhookEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/endpoints/{id}/enable"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookAck>(),
            EnableWebhookEndpointError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookEndpointArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWebhookEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Your delivery destinations, oldest first. The signing secret is never returned here: it is shown once when an endpoint is created and again when it is rotated. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookEndpointArray> ListWebhookEndpoints(ListWebhookEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/endpoints"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookEndpointArray>(),
            ListWebhookEndpointsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate a webhook endpoint secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookEndpointSecret"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RotateWebhookEndpointSecretError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Issue a new signing secret for the endpoint and return it. The previous secret keeps verifying for 24 hours, so a receiver can accept both while it rolls over. This and endpoint creation are the only responses that carry a secret. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookEndpointSecret> RotateWebhookEndpointSecret(RotateWebhookEndpointSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/endpoints/{id}/rotate"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookEndpointSecret>(),
            RotateWebhookEndpointSecretError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send a test delivery
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWebhookDeliveryQueued"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TestWebhookEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Queue a <c>webhook.test</c> event to the endpoint so you can confirm your receiver and your signature verification work end to end. The delivery appears in the endpoint's delivery log like any other. It is a real signed delivery, so it is priced like one: it counts against today's delivery budget, and it is refused on a plan without webhook delivery or once that budget is spent. A refusal here never pauses a subscription. Authenticate with an API key or a signed-in dashboard session. Costs no credits.
    /// </remarks>
    public Task<ApiResponseWebhookDeliveryQueued> TestWebhookEndpoint(TestWebhookEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhooks/endpoints/{id}/test"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("0xArchive-Version", request.XArchiveVersion0),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWebhookDeliveryQueued>(),
            TestWebhookEndpointError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
