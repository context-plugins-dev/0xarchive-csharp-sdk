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
using Xarchive0.Requests.Hip4OutcomesOrders;

namespace Xarchive0.Api;

/// <summary>
/// Order lifecycle events for HIP-4 outcome markets: placements, cancellations, fills, and TP/SL triggers.
/// </summary>
public sealed class Hip4OutcomesOrders
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip4OutcomesOrders(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-4 order flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidHip4OrdersFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4OrderFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get per-minute order flow aggregation for a HIP-4 outcome side. Shows order placement and cancellation rates over time.
    /// </remarks>
    public Task<V1HyperliquidHip4OrdersFlowResponse> GetHip4OrderFlow(GetHip4OrderFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/orders/{symbol}/flow"),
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
            JsonResponse.Create<V1HyperliquidHip4OrdersFlowResponse>(),
            GetHip4OrderFlowError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 order history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidHip4OrdersHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4OrderHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get order lifecycle events for a HIP-4 outcome side. Includes order placements, modifications, fills, cancellations, and triggers.
    /// </remarks>
    public Task<V1HyperliquidHip4OrdersHistoryResponse> GetHip4OrderHistory(GetHip4OrderHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/orders/{symbol}/history"),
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
            JsonResponse.Create<V1HyperliquidHip4OrdersHistoryResponse>(),
            GetHip4OrderHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 TP/SL orders
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidHip4OrdersTpslResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4TpslError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get take-profit and stop-loss order events for a HIP-4 outcome side. Shows TP/SL placements, triggers, and cancellations.
    /// </remarks>
    public Task<V1HyperliquidHip4OrdersTpslResponse> GetHip4Tpsl(GetHip4TpslRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/orders/{symbol}/tpsl"),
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
            JsonResponse.Create<V1HyperliquidHip4OrdersTpslResponse>(),
            GetHip4TpslError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
