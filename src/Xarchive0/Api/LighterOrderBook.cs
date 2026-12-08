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
using Xarchive0.Requests.LighterOrderBook;

namespace Xarchive0.Api;

/// <summary>
/// Lighter L2 order book snapshots with configurable granularity. Checkpoint history starts January 29, 2026; 30s/10s/1s start January 30, 2026; tick reconstruction available.
/// </summary>
public sealed class LighterOrderBook
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterOrderBook(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Lighter order book
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOrderBook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterOrderbookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest order book snapshot for a coin, or at a specific timestamp. Returns L2 depth with price, size, and order count at each level. Tick-level resolution. The book's <c>timestamp</c> is the time of its last recorded change at or before the requested instant, or of the checkpoint when nothing changed after it (for the latest book, the newest of these), not the instant requested.
    /// </remarks>
    public Task<ApiResponseOrderBook> GetLighterOrderbook(GetLighterOrderbookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/orderbook/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("timestamp", request.Timestamp), new Param("depth", request.Depth)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOrderBook>(),
            GetLighterOrderbookError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter order book history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOrderBookArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterOrderbookHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical order book snapshots within a time range with configurable resolution. Checkpoint history starts January 29, 2026; 30s/10s/1s start January 30, 2026. Use 'granularity' parameter to control data resolution. At <c>30s</c>, <c>10s</c> and <c>1s</c> granularity, a window that ends after the book's newest recorded change or checkpoint stops there instead of repeating the last book up to <c>end</c>.
    /// <para>
    /// <b>Tick-Level Data:</b>
    /// When <c>granularity=tick</c>, the response format changes. Instead of returning snapshots in the <c>data</c> array, it returns:
    /// - <c>checkpoint</c>: Full orderbook state at the start of the time range
    /// - <c>deltas</c>: Array of incremental changes to apply to the checkpoint
    /// </para>
    /// <para>
    /// This is the most efficient format for reconstructing high-frequency orderbook states. Use the SDK's <c>OrderBookReconstructor</c> class for client-side reconstruction.
    /// </para>
    /// </remarks>
    public Task<ApiResponseOrderBookArray> GetLighterOrderbookHistory(GetLighterOrderbookHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/orderbook/{symbol}/history"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("cursor_seq", request.CursorSeq),
                new Param("limit", request.Limit),
                new Param("depth", request.Depth),
                new Param("granularity", request.Granularity),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOrderBookArray>(),
            GetLighterOrderbookHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
