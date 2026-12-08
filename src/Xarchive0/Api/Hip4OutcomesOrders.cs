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
    /// Get order flow aggregation for a HIP-4 outcome side, in buckets of <c>interval</c> (1m by default). Shows order placement and cancellation rates over time.
    /// <para>
    /// <b>Buckets:</b> each bucket is labelled by its open time in UTC, and buckets open on multiples of the bucket width since the Unix epoch. A bucket with no order events is omitted. A bucket counts only the events inside <c>[start, end)</c>, so when <c>start</c> or <c>end</c> falls inside a bucket, that first or last bucket is partial; <c>start</c> and <c>end</c> on bucket opens give whole buckets.
    /// </para>
    /// <para>
    /// <b>Pagination:</b> results are oldest first. When <c>meta.has_more</c> is <c>true</c>, pass the string <c>meta.next_cursor</c> unchanged as <c>cursor</c> with the same filters to get the next page. Stop when <c>meta.has_more</c> is <c>false</c>.
    /// </para>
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
                new Param("interval", request.Interval),
                new Param("granularity", request.Granularity),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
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
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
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
                new Param("triggered", request.Triggered),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1HyperliquidHip4OrdersTpslResponse>(),
            GetHip4TpslError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 TWAP order events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTwapArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4TwapError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// TWAP order status events: <c>activated</c>, <c>waitingForTrigger</c>, <c>finished</c>, <c>terminated</c>, <c>stopped</c>, and <c>error</c>. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one HIP-4 outcome side. HIP-4 TWAP orders placed before capture began were not recorded; history starts at the first captured TWAP. Events are ordered oldest first. Page with <c>meta.next_cursor</c> until <c>meta.has_more</c> is false. A page never ends partway through a millisecond, so it can hold fewer events than <c>limit</c>.
    /// </remarks>
    public Task<ApiResponseTwapArray> GetHip4Twap(GetHip4TwapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/twap/{symbol}"),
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
            GetHip4TwapError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 TWAP order events by wallet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTwapArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4UserTwapError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// TWAP order status events: <c>activated</c>, <c>waitingForTrigger</c>, <c>finished</c>, <c>terminated</c>, <c>stopped</c>, and <c>error</c>. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one wallet on HIP-4 outcome markets. HIP-4 TWAP orders placed before capture began were not recorded; history starts at the first captured TWAP. Events are ordered oldest first. Page with <c>meta.next_cursor</c> until <c>meta.has_more</c> is false. A page never ends partway through a millisecond, so it can hold fewer events than <c>limit</c>.
    /// </remarks>
    public Task<ApiResponseTwapArray> GetHip4UserTwap(GetHip4UserTwapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/twap/user/{user}"),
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
            GetHip4UserTwapError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
