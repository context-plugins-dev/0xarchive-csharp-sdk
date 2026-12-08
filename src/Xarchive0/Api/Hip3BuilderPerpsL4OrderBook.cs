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
using Xarchive0.Requests.Hip3BuilderPerpsL4OrderBook;

namespace Xarchive0.Api;

/// <summary>
/// Individual order-level (L4) orderbook data for HIP-3 builder perps.
/// </summary>
public sealed class Hip3BuilderPerpsL4OrderBook
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsL4OrderBook(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 L4 orderbook diffs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidHip3OrderbookL4DiffsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3L4DiffsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get per-order diff events for the HIP-3 L4 orderbook. Each diff represents an individual order placement, modification, fill, or cancellation. Diff items may include an optional insert_before field (order ID or null): for a new ALO order granted queue priority, it names the resting order this one is inserted ahead of within its price level. null or absent means tail append. Present on data from 2026-07-21 onward.
    /// </remarks>
    public Task<V1HyperliquidHip3OrderbookL4DiffsResponse> GetHip3L4Diffs(GetHip3L4DiffsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orderbook/{symbol}/l4/diffs"),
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
            JsonResponse.Create<V1HyperliquidHip3OrderbookL4DiffsResponse>(),
            GetHip3L4DiffsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 L4 orderbook history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseL4OrderBookArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3L4HistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical L4 orderbook checkpoint list for a HIP-3 symbol. Each checkpoint is a full L4 snapshot that can be used as a starting point for replay. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.
    /// </remarks>
    public Task<ApiResponseL4OrderBookArray> GetHip3L4History(GetHip3L4HistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orderbook/{symbol}/l4/history"),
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
            JsonResponse.Create<ApiResponseL4OrderBookArray>(),
            GetHip3L4HistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 L4 orderbook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseL4OrderBook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3L4OrderbookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the all-level L4 (individual order-level) orderbook reconstruction for a HIP-3 symbol. Shows resting orders across all served levels with price, size, and order ID. Returns the latest snapshot if no timestamp is provided. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.
    /// </remarks>
    public Task<ApiResponseL4OrderBook> GetHip3L4Orderbook(GetHip3L4OrderbookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orderbook/{symbol}/l4"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("timestamp", request.Timestamp), new Param("depth", request.Depth)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseL4OrderBook>(),
            GetHip3L4OrderbookError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
