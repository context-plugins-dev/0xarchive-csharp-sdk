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
using Xarchive0.Requests.Hip3BuilderPerpsFullDepthL2OrderBook;

namespace Xarchive0.Api;

/// <summary>
/// Full-depth aggregated L2 order book snapshots, checkpoint history, and diffs for HIP-3 builder perps derived from L4 data. Full-depth checkpoints and diffs where available.
/// </summary>
public sealed class Hip3BuilderPerpsFullDepthL2OrderBook
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsFullDepthL2OrderBook(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 full-depth L2 order book diffs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseL2OrderBookDiffArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3FullDepthL2DiffsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get tick-level aggregate L2 diffs derived from L4 deltas for HIP-3.
    /// </remarks>
    public Task<ApiResponseL2OrderBookDiffArray> GetHip3FullDepthL2Diffs(GetHip3FullDepthL2DiffsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orderbook/{symbol}/l2/diffs"),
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
            JsonResponse.Create<ApiResponseL2OrderBookDiffArray>(),
            GetHip3FullDepthL2DiffsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 full-depth L2 order book history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFullDepthL2OrderBookArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3FullDepthL2HistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get paginated full-depth L2 checkpoint snapshots derived from L4 data for HIP-3 from April 1, 2026 01:09 UTC onward. The route returns full checkpoint depth; it does not currently accept a per-request depth override.
    /// </remarks>
    public Task<ApiResponseFullDepthL2OrderBookArray> GetHip3FullDepthL2History(GetHip3FullDepthL2HistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orderbook/{symbol}/l2/history"),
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
            JsonResponse.Create<ApiResponseFullDepthL2OrderBookArray>(),
            GetHip3FullDepthL2HistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 full-depth L2 order book
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFullDepthL2OrderBook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3FullDepthL2OrderbookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a full-depth aggregated L2 order book snapshot derived from L4 data for HIP-3. Use this route when you need full-depth aggregated L2 from April 1, 2026 01:09 UTC onward. The native /orderbook route remains capped at 20 venue-native levels.
    /// </remarks>
    public Task<ApiResponseFullDepthL2OrderBook> GetHip3FullDepthL2Orderbook(GetHip3FullDepthL2OrderbookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orderbook/{symbol}/l2"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("timestamp", request.Timestamp), new Param("depth", request.Depth)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseFullDepthL2OrderBook>(),
            GetHip3FullDepthL2OrderbookError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
