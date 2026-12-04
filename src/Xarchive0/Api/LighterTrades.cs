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
using Xarchive0.Requests.LighterTrades;

namespace Xarchive0.Api;

/// <summary>
/// Lighter historical fill data across more than 200 markets. Served history begins August 27, 2025, with exact starts varying by market.
/// </summary>
public sealed class LighterTrades
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterTrades(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get recent Lighter trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterTradeArray0XArchiveLighterTradesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterRecentTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the most recent trades for a coin, ordered by timestamp descending.
    /// </remarks>
    public Task<ApiResponseLighterTradeArray0XArchiveLighterTradesApi> GetLighterRecentTrades(GetLighterRecentTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/trades/{symbol}/recent"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterTradeArray0XArchiveLighterTradesApi>(),
            GetLighterRecentTradesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterTradeArray0XArchiveLighterTradesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical trades (fills) for a coin within a time range. Served fill history begins August 27, 2025; exact starts vary by market.
    /// <para>
    /// <b>Pagination:</b> Use the <c>cursor</c> parameter with the value from the previous response's <c>next_cursor</c> for efficient pagination.
    /// </para>
    /// </remarks>
    public Task<ApiResponseLighterTradeArray0XArchiveLighterTradesApi> GetLighterTrades(GetLighterTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/trades/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterTradeArray0XArchiveLighterTradesApi>(),
            GetLighterTradesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
