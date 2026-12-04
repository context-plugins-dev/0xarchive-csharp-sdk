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
using Xarchive0.Requests.Hip3BuilderPerpsConvenience;

namespace Xarchive0.Api;

/// <summary>
/// HIP-3 convenience endpoints: freshness, summary, and price history.
/// </summary>
public sealed class Hip3BuilderPerpsConvenience
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsConvenience(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 cumulative volume delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCvdBucketArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3CvdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get hourly cumulative volume delta buckets for a HIP-3 builder-perp symbol. Live responses currently meter this route at 1 credit per request. Preserve the builder prefix and symbol case.
    /// </remarks>
    public Task<ApiResponseCvdBucketArray> GetHip3Cvd(GetHip3CvdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/cvd/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("start", request.Start), new Param("end", request.End), new Param("interval", request.Interval)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCvdBucketArray>(),
            GetHip3CvdError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 data freshness
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCoinFreshness"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3FreshnessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check when data was last updated for each data type for a specific HIP-3 coin. Coin names are case-sensitive.
    /// </remarks>
    public Task<ApiResponseCoinFreshness> GetHip3Freshness(GetHip3FreshnessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/freshness/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCoinFreshness>(),
            GetHip3FreshnessError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 price history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePriceSnapshotArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3PriceHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get mark/oracle/mid price history. Lightweight projection of open interest data. Coin names are case-sensitive.
    /// </remarks>
    public Task<ApiResponsePriceSnapshotArray> GetHip3PriceHistory(GetHip3PriceHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/prices/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("interval", request.Interval),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponsePriceSnapshotArray>(),
            GetHip3PriceHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 market summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCoinSummary"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3SummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a combined market summary including price, mid price, funding, and open interest in a single call.
    /// </remarks>
    public Task<ApiResponseCoinSummary> GetHip3Summary(GetHip3SummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/summary/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCoinSummary>(),
            GetHip3SummaryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
