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
using Xarchive0.Requests.LighterL3OrderBook;

namespace Xarchive0.Api;

/// <summary>
/// Individual order-level (L3) orderbook data for Lighter. Data from March 2026.
/// </summary>
public sealed class LighterL3OrderBook
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterL3OrderBook(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Lighter L3 orderbook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseL3OrderBook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterL3OrderbookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the current Lighter L3 order-level snapshot with price, remaining size, order_index, and owner_account_index. Returns up to 250 resting orders per side.
    /// </remarks>
    public Task<ApiResponseL3OrderBook> GetLighterL3Orderbook(GetLighterL3OrderbookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/l3orderbook/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("timestamp", request.Timestamp),
                new Param("account", request.Account),
                new Param("depth", request.Depth),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseL3OrderBook>(),
            GetLighterL3OrderbookError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter L3 orderbook history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseL3OrderBookArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterL3OrderbookHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical Lighter L3 order-level snapshots with price, remaining size, order_index, and owner_account_index. The public checkpoint-history response is an array of snapshots; each snapshot returns up to 250 resting orders per side. Optional <c>granularity</c> selects checkpoint, 30s, 10s, 1s, or tick resolution (checkpoint default); optional <c>account</c> filters by numeric account index. Data available from March 2026.
    /// </remarks>
    public Task<ApiResponseL3OrderBookArray> GetLighterL3OrderbookHistory(GetLighterL3OrderbookHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/l3orderbook/{symbol}/history"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("granularity", request.Granularity),
                new Param("account", request.Account),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseL3OrderBookArray>(),
            GetLighterL3OrderbookHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
