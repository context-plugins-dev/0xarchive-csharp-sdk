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
using Xarchive0.Requests.Hip4OutcomesOutcomes;

namespace Xarchive0.Api;

/// <summary>
/// HIP-4 outcome market discovery (one row per outcome, both sides combined). Use these to enumerate live and settled binary outcome markets. Data from May 2026.
/// </summary>
public sealed class Hip4OutcomesOutcomes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip4OutcomesOutcomes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-4 outcome detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip4OutcomeAggregate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4OutcomeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a single HIP-4 outcome by <c>outcome_id</c>. Response uses <c>Hip4OutcomeAggregate</c> WITH <c>aggregated_oi</c> populated: latest both-sides OI snapshot including <c>outcome_display_open_interest_contracts</c> (sum of side0 + side1), <c>paired_set_supply_contracts</c> (paired-set notional), and <c>side_supply_parity</c> (whether side0 == side1 within tolerance). Currency is always <c>USDH</c>. Data available from May 2026.
    /// </remarks>
    public Task<ApiResponseHip4OutcomeAggregate> GetHip4Outcome(GetHip4OutcomeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/outcomes/{outcome_id}"),
            [new TemplateParam("outcome_id", request.OutcomeId)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip4OutcomeAggregate>(),
            GetHip4OutcomeError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 outcome by slug
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip4OutcomeAggregate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4OutcomeBySlugError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Look up a HIP-4 outcome aggregate by synthesized outcome slug or side slug, for example <c>btc-above-78213-may-04-0600</c> or <c>btc-above-78213-yes-may-04-0600</c>. Returns the same aggregate shape as <c>/outcomes/{outcome_id}</c> with <c>aggregated_oi</c> populated when available.
    /// </remarks>
    public Task<ApiResponseHip4OutcomeAggregate> GetHip4OutcomeBySlug(GetHip4OutcomeBySlugRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/outcomes/by-slug/{slug}"),
            [new TemplateParam("slug", request.Slug)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip4OutcomeAggregate>(),
            GetHip4OutcomeBySlugError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List HIP-4 outcomes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip4OutcomeAggregateArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHip4OutcomesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List HIP-4 outcome markets (one row per outcome, both sides combined). Optional <c>is_settled</c> filter. Cursor pagination. Response uses <c>Hip4OutcomeAggregate</c> and OMITS the <c>aggregated_oi</c> field. Use <c>/outcomes/{outcome_id}</c> to fetch a single outcome with <c>aggregated_oi</c> populated. Data available from May 2026.
    /// </remarks>
    public Task<ApiResponseHip4OutcomeAggregateArray> ListHip4Outcomes(ListHip4OutcomesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/outcomes"),
            [],
            [
                new Param("is_settled", request.IsSettled),
                new Param("slug", request.Slug),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip4OutcomeAggregateArray>(),
            ListHip4OutcomesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
