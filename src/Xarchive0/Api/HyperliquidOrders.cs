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
    /// Get per-minute order flow aggregation for a symbol. Shows order placement and cancellation rates over time.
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
                new Param("granularity", request.Granularity),
            ],
            [],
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
            [],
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
            ],
            [],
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
    /// Currently pending stop-loss and take-profit trigger orders grouped into price buckets near the current mid/mark price. These are voluntary trigger orders, not projected forced liquidations; for forced-liquidation levels use /liquidations/{symbol}/levels. Current-state map with an as_of freshness timestamp. Historical snapshots (15-minute cadence, retained from 2026-07-27) are at the /history variant.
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
            [],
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
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseTriggerLevelsHistory>(),
            GetHyperliquidTriggerLevelsHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
