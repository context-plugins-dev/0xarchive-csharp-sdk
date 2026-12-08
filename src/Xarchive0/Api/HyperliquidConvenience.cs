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
using Xarchive0.Requests.HyperliquidConvenience;

namespace Xarchive0.Api;

/// <summary>
/// Hyperliquid convenience endpoints: freshness, summary, and price history.
/// </summary>
public sealed class HyperliquidConvenience
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HyperliquidConvenience(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Hyperliquid cumulative volume delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCvdBucketArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidCvdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get cumulative volume delta buckets for a Hyperliquid core symbol: taker buy and sell notional per bucket, their difference, and a running total. Intervals of 1h and longer roll up hourly totals; 1m, 5m, 15m and 30m are summed from taker fills. Live responses currently meter this route at 1 credit per request. Use <c>start</c>, <c>end</c>, and <c>interval</c> to bound the returned window.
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
    public Task<ApiResponseCvdBucketArray> GetHyperliquidCvd(GetHyperliquidCvdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/cvd/{symbol}"),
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
            GetHyperliquidCvdError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get data freshness
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCoinFreshness"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidFreshnessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check when data was last updated for each data type for a specific coin.
    /// </remarks>
    public Task<ApiResponseCoinFreshness> GetHyperliquidFreshness(GetHyperliquidFreshnessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/freshness/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCoinFreshness>(),
            GetHyperliquidFreshnessError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get aggregated liquidation volume
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLiquidationVolumeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidLiquidationVolumeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get pre-aggregated liquidation volumes in time-bucketed intervals. Returns total, long, and short USD volumes with counts.
    /// </remarks>
    public Task<ApiResponseLiquidationVolumeArray> GetHyperliquidLiquidationVolume(GetHyperliquidLiquidationVolumeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/liquidations/{symbol}/volume"),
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
            JsonResponse.Create<ApiResponseLiquidationVolumeArray>(),
            GetHyperliquidLiquidationVolumeError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get price history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePriceSnapshotArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidPriceHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get mark/oracle price history. Lightweight projection of open interest data returning only price fields.
    /// </remarks>
    public Task<ApiResponsePriceSnapshotArray> GetHyperliquidPriceHistory(GetHyperliquidPriceHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/prices/{symbol}"),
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
            GetHyperliquidPriceHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get market summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCoinSummary"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a combined market summary including price, funding, OI, volume, and liquidation data in a single call.
    /// </remarks>
    public Task<ApiResponseCoinSummary> GetHyperliquidSummary(GetHyperliquidSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/summary/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCoinSummary>(),
            GetHyperliquidSummaryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
