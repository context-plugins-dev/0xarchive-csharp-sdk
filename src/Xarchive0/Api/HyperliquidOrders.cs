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
using Xarchive0.Requests.HyperliquidOrders;

namespace Xarchive0.Api;

/// <summary>
/// Order lifecycle events for Hyperliquid perpetuals: placements, cancellations, fills, and TP/SL triggers.
/// </summary>
public sealed class HyperliquidOrders
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HyperliquidOrders(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Hyperliquid order flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidOrdersFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidOrderFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get order flow aggregation for a symbol, in buckets of <c>interval</c> (1m by default). Shows order placement and cancellation rates over time.
    /// <para>
    /// <b>Buckets:</b> each bucket is labelled by its open time in UTC, and buckets open on multiples of the bucket width since the Unix epoch. A bucket with no order events is omitted. A bucket counts only the events inside <c>[start, end)</c>, so when <c>start</c> or <c>end</c> falls inside a bucket, that first or last bucket is partial; <c>start</c> and <c>end</c> on bucket opens give whole buckets.
    /// </para>
    /// <para>
    /// <b>Pagination:</b> results are oldest first. When <c>meta.has_more</c> is <c>true</c>, pass the string <c>meta.next_cursor</c> unchanged as <c>cursor</c> with the same filters to get the next page. Stop when <c>meta.has_more</c> is <c>false</c>.
    /// </para>
    /// </remarks>
    public Task<V1HyperliquidOrdersFlowResponse> GetHyperliquidOrderFlow(GetHyperliquidOrderFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/orders/{symbol}/flow"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("interval", request.Interval),
                new Param("granularity", request.Granularity),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1HyperliquidOrdersFlowResponse>(),
            GetHyperliquidOrderFlowError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid order history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidOrdersHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidOrderHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get order lifecycle events for a symbol. Includes order placements, modifications, fills, cancellations, and triggers.
    /// </remarks>
    public Task<V1HyperliquidOrdersHistoryResponse> GetHyperliquidOrderHistory(GetHyperliquidOrderHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/orders/{symbol}/history"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("status", request.Status),
                new Param("order_type", request.OrderType),
                new Param("triggered", request.Triggered),
                new Param("user", request.User),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1HyperliquidOrdersHistoryResponse>(),
            GetHyperliquidOrderHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid TP/SL orders
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidOrdersTpslResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidTpslError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get take-profit and stop-loss order events for a symbol. Shows TP/SL placements, triggers, and cancellations.
    /// </remarks>
    public Task<V1HyperliquidOrdersTpslResponse> GetHyperliquidTpsl(GetHyperliquidTpslRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/orders/{symbol}/tpsl"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("user", request.User),
                new Param("triggered", request.Triggered),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1HyperliquidOrdersTpslResponse>(),
            GetHyperliquidTpslError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid trigger levels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTriggerLevels"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidTriggerLevelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Currently pending stop-loss and take-profit trigger orders grouped into price buckets near the current mid/mark price. These are voluntary trigger orders, not projected forced liquidations; for forced-liquidation levels use /liquidations/{symbol}/levels. Current-state map: <c>as_of</c> is the block time of the newest trigger-order event it reflects and <c>as_of_block</c> the last block it reflects, both <c>null</c> when unknown. Historical snapshots (15-minute cadence, retained from 2026-07-27) are at the /history variant.
    /// </remarks>
    public Task<ApiResponseTriggerLevels> GetHyperliquidTriggerLevels(GetHyperliquidTriggerLevelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/orders/{symbol}/trigger-levels"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("range_pct", request.RangePct),
                new Param("buckets", request.Buckets),
                new Param("side", request.Side),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseTriggerLevels>(),
            GetHyperliquidTriggerLevelsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid trigger levels history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTriggerLevelsHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidTriggerLevelsHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Historical trigger-levels snapshots (15-minute cadence, retained from 2026-07-27), ascending by snapshot_ts. Cursor pagination: pass start/end/limit and follow meta.next_cursor as the cursor parameter. summary=true lists snapshots cheaply without histograms.
    /// </remarks>
    public Task<ApiResponseTriggerLevelsHistory> GetHyperliquidTriggerLevelsHistory(GetHyperliquidTriggerLevelsHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/orders/{symbol}/trigger-levels/history"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("summary", request.Summary),
                new Param("range_pct", request.RangePct),
                new Param("buckets", request.Buckets),
                new Param("side", request.Side),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseTriggerLevelsHistory>(),
            GetHyperliquidTriggerLevelsHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid TWAP order events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTwapArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidTwapError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// TWAP order status events: <c>activated</c>, <c>waitingForTrigger</c>, <c>finished</c>, <c>terminated</c>, <c>stopped</c>, and <c>error</c>. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one Hyperliquid perpetual market. History starts June 17, 2026 18:00 UTC; a window that ends before then returns an empty page with <c>meta.coverage_from</c> and <c>meta.notice</c>. Events are ordered oldest first. Page with <c>meta.next_cursor</c> until <c>meta.has_more</c> is false. A page never ends partway through a millisecond, so it can hold fewer events than <c>limit</c>.
    /// </remarks>
    public Task<ApiResponseTwapArray> GetHyperliquidTwap(GetHyperliquidTwapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/twap/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseTwapArray>(),
            GetHyperliquidTwapError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid TWAP order events by wallet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTwapArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidUserTwapError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// TWAP order status events: <c>activated</c>, <c>waitingForTrigger</c>, <c>finished</c>, <c>terminated</c>, <c>stopped</c>, and <c>error</c>. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one wallet on Hyperliquid perpetuals. History starts June 17, 2026 18:00 UTC. Events are ordered oldest first. Page with <c>meta.next_cursor</c> until <c>meta.has_more</c> is false. A page never ends partway through a millisecond, so it can hold fewer events than <c>limit</c>.
    /// </remarks>
    public Task<ApiResponseTwapArray> GetHyperliquidUserTwap(GetHyperliquidUserTwapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/twap/user/{user}"),
            [new TemplateParam("user", request.User)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseTwapArray>(),
            GetHyperliquidUserTwapError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
