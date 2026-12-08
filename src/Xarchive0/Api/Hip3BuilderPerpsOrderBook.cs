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
using Xarchive0.Requests.Hip3BuilderPerpsOrderBook;

namespace Xarchive0.Api;

/// <summary>
/// HIP-3 Builder Perps venue-native L2 order book snapshots. Native Hyperliquid source snapshots are capped at 20 levels per side; use the full-depth L2 routes for full-depth aggregated L2.
/// </summary>
public sealed class Hip3BuilderPerpsOrderBook
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsOrderBook(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 native L2 order book (20 levels)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOrderBook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3OrderbookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest venue-native HIP-3 L2 order book snapshot, or a snapshot at a specific timestamp. This native route is capped at the 20 price levels per side provided by Hyperliquid source snapshots. Use <c>/v1/hyperliquid/hip3/orderbook/{symbol}/l2</c> for full-depth aggregated L2 derived from L4. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.orderbook</c> before relying on historical availability.
    /// </remarks>
    public Task<ApiResponseOrderBook> GetHip3Orderbook(GetHip3OrderbookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orderbook/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("timestamp", request.Timestamp), new Param("depth", request.Depth)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOrderBook>(),
            GetHip3OrderbookError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 native L2 order book history (20 levels)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOrderBookArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3OrderbookHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical venue-native HIP-3 L2 order book snapshots within a time range. Historical windows use <c>start</c> and <c>end</c> Unix-millisecond query parameters. This native route is capped at 20 price levels per side; use <c>/v1/hyperliquid/hip3/orderbook/{symbol}/l2/history</c> for full-depth checkpoint history derived from L4.
    /// </remarks>
    public Task<ApiResponseOrderBookArray> GetHip3OrderbookHistory(GetHip3OrderbookHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orderbook/{symbol}/history"),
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
            GetHip3OrderbookHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
