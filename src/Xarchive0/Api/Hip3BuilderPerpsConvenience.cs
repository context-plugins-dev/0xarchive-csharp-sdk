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
    /// Get cumulative volume delta buckets for a HIP-3 builder-perp symbol: taker buy and sell notional per bucket, their difference, and a running total. Intervals of 1h and longer roll up hourly totals; 1m, 5m, 15m and 30m are summed from taker fills. Live responses currently meter this route at 1 credit per request. Preserve the builder prefix and symbol case.
    /// <para>
    /// <b>Buckets:</b> each bucket is labelled by its open time in UTC and is omitted when it holds no trades. 4h, 1d and 1w buckets open on UTC epoch boundaries, so 1w buckets open on Thursdays. Below 1h, a bucket is returned when it opens inside <c>[start, end]</c>, and it always covers its full interval. From 1h up, each bucket sums the hours that open inside <c>[start, end]</c>, so at 4h, 1d and 1w the first and last buckets of a window can be partial.
    /// </para>
    /// <para>
    /// <b>Pagination:</b> a page holds up to <c>limit</c> buckets (default 500, max 10000). While more buckets may follow inside <c>[start, end]</c>, <c>meta.next_cursor</c> is set: pass it back as <c>cursor</c> with <c>start</c>, <c>end</c> and <c>interval</c> unchanged, and stop when it is absent. Below 1h a page can hold fewer than <c>limit</c> buckets and still carry a cursor, so stop on the cursor, not on a short page. At the default <c>limit</c>, a window of up to 500 buckets is always one page. Without <c>start</c> or <c>cursor</c>, the response is the newest <c>limit</c> buckets of the 24 hours before <c>end</c> (or before now, when <c>end</c> is later), with no cursor.
    /// </para>
    /// <para>
    /// <b>Running total:</b> <c>cumulative_delta</c> is a running total of <c>delta</c> from the first bucket of each response, so it restarts on every page. To join pages, rebuild it from <c>delta</c>. A response that is one page of several says so in <c>meta.notice</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResponseCvdBucketArray> GetHip3Cvd(GetHip3CvdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/cvd/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("interval", request.Interval),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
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
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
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
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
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
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCoinSummary>(),
            GetHip3SummaryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
