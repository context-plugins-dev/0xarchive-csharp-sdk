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
using Xarchive0.Requests.LighterOnRobinhoodChainTrades;

namespace Xarchive0.Api;

/// <summary>
/// Lighter on Robinhood Chain trade history from the venue launch on June 26, 2026 20:10:26 UTC. History is canonical up to <c>meta.finalized_through</c>, about a day behind; <c>/recent</c> serves the preliminary tier.
/// </summary>
public sealed class LighterOnRobinhoodChainTrades
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterOnRobinhoodChainTrades(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get recent Lighter on Robinhood Chain trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterTradeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterRecentTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the most recent Lighter on Robinhood Chain trades, ordered by timestamp descending. Includes preliminary real-time rows (<c>source: "ws"</c>) past <c>meta.finalized_through</c>; <c>meta.preliminary_row_count</c> reports how many rows in the page are not final yet.
    /// </remarks>
    public Task<ApiResponseLighterTradeArray> GetRhLighterRecentTrades(GetRhLighterRecentTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/trades/{symbol}/recent"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("limit", request.Limit), new Param("side", request.Side)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterTradeArray>(),
            GetRhLighterRecentTradesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter on Robinhood Chain trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterTradeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get canonical Lighter on Robinhood Chain trades (two fill rows per trade, one per account) within a time range. Served from the venue launch on June 26, 2026 20:10:26 UTC. History is canonical only: <c>end</c> is clamped to <c>meta.finalized_through</c>, about a day behind real time, and <c>meta.requested_end</c> plus <c>meta.clamped_to</c> report a clamp. Use <c>/recent</c> for the preliminary tier.
    /// <para>
    /// <b>Pagination:</b> Use the <c>cursor</c> parameter with the value from the previous response's <c>next_cursor</c> for efficient pagination.
    /// </para>
    /// </remarks>
    public Task<ApiResponseLighterTradeArray> GetRhLighterTrades(GetRhLighterTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/trades/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("side", request.Side),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterTradeArray>(),
            GetRhLighterTradesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
