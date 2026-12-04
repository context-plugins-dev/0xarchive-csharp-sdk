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
using Xarchive0.Requests.Hip3BuilderPerpsOrders;

namespace Xarchive0.Api;

/// <summary>
/// Order lifecycle events for HIP-3 builder perps.
/// </summary>
public sealed class Hip3BuilderPerpsOrders
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsOrders(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 order flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidHip3OrdersFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3OrderFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get per-minute order flow aggregation for a HIP-3 symbol. Shows order placement and cancellation rates over time.
    /// </remarks>
    public Task<V1HyperliquidHip3OrdersFlowResponse> GetHip3OrderFlow(GetHip3OrderFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orders/{symbol}/flow"),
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
            JsonResponse.Create<V1HyperliquidHip3OrdersFlowResponse>(),
            GetHip3OrderFlowError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 order history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidHip3OrdersHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3OrderHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get order lifecycle events for a HIP-3 symbol. Includes order placements, modifications, fills, cancellations, and triggers.
    /// </remarks>
    public Task<V1HyperliquidHip3OrdersHistoryResponse> GetHip3OrderHistory(GetHip3OrderHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orders/{symbol}/history"),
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
            JsonResponse.Create<V1HyperliquidHip3OrdersHistoryResponse>(),
            GetHip3OrderHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 TP/SL orders
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidHip3OrdersTpslResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3TpslError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get take-profit and stop-loss order events for a HIP-3 symbol. Shows TP/SL placements, triggers, and cancellations.
    /// </remarks>
    public Task<V1HyperliquidHip3OrdersTpslResponse> GetHip3Tpsl(GetHip3TpslRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orders/{symbol}/tpsl"),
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
            JsonResponse.Create<V1HyperliquidHip3OrdersTpslResponse>(),
            GetHip3TpslError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
