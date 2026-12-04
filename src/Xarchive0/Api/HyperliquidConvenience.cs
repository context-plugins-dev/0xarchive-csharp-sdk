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
    /// Get hourly cumulative volume delta buckets for a Hyperliquid core symbol. Live responses currently meter this route at 1 credit per request. Use <c>start</c>, <c>end</c>, and <c>interval</c> to bound the returned window.
    /// </remarks>
    public Task<ApiResponseCvdBucketArray> GetHyperliquidCvd(GetHyperliquidCvdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/cvd/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("start", request.Start), new Param("end", request.End), new Param("interval", request.Interval)],
            [],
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
            [],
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
            [],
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
            [],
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
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCoinSummary>(),
            GetHyperliquidSummaryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
