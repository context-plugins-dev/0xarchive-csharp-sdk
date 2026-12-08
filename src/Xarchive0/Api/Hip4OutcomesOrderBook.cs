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
using Xarchive0.Requests.Hip4OutcomesOrderBook;

namespace Xarchive0.Api;

/// <summary>
/// HIP-4 outcome markets L2 and L4 order book snapshots and diffs. Coins are referenced by numeric id (0, 1, 10, 11, ...); the <c>#</c>-prefixed form is also accepted. Data from May 2026.
/// </summary>
public sealed class Hip4OutcomesOrderBook
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip4OutcomesOrderBook(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-4 L4 orderbook diffs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1HyperliquidHip4OrderbookL4DiffsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4L4DiffsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get per-order diff events for the HIP-4 L4 orderbook. Each diff represents an individual order placement, modification, fill, or cancellation. Diff items may include an optional insert_before field (order ID or null): for a new ALO order granted queue priority, it names the resting order this one is inserted ahead of within its price level. null or absent means tail append. Present on data from 2026-07-21 onward.
    /// </remarks>
    public Task<V1HyperliquidHip4OrderbookL4DiffsResponse> GetHip4L4Diffs(GetHip4L4DiffsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/orderbook/{symbol}/l4/diffs"),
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
            JsonResponse.Create<V1HyperliquidHip4OrderbookL4DiffsResponse>(),
            GetHip4L4DiffsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 L4 orderbook history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseL4OrderBookArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4L4HistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical L4 orderbook checkpoint list for a HIP-4 outcome side. Each checkpoint is a full L4 snapshot that can be used as a starting point for replay. The <c>limit</c> parameter defaults to 100 and is capped at 1000. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.
    /// </remarks>
    public Task<ApiResponseL4OrderBookArray> GetHip4L4History(GetHip4L4HistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/orderbook/{symbol}/l4/history"),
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
            GetHip4L4HistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 L4 orderbook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseL4OrderBook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4L4OrderbookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the full L4 (individual order-level) orderbook reconstruction for a HIP-4 outcome side. Returns the latest snapshot if no timestamp is provided. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.
    /// </remarks>
    public Task<ApiResponseL4OrderBook> GetHip4L4Orderbook(GetHip4L4OrderbookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/orderbook/{symbol}/l4"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("timestamp", request.Timestamp), new Param("depth", request.Depth)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseL4OrderBook>(),
            GetHip4L4OrderbookError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 order book
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOrderBook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4OrderbookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest L2 order book snapshot for a HIP-4 outcome side, or at a specific timestamp. Returns L2 depth with price, size, and order count at each level. Data available from May 2026.
    /// </remarks>
    public Task<ApiResponseOrderBook> GetHip4Orderbook(GetHip4OrderbookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/orderbook/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("timestamp", request.Timestamp), new Param("depth", request.Depth)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOrderBook>(),
            GetHip4OrderbookError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 order book history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOrderBookArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4OrderbookHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical L2 order book snapshots within a time range with cursor pagination. Data available from May 2026.
    /// </remarks>
    public Task<ApiResponseOrderBookArray> GetHip4OrderbookHistory(GetHip4OrderbookHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/orderbook/{symbol}/history"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("depth", request.Depth),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOrderBookArray>(),
            GetHip4OrderbookHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
