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
using Xarchive0.Requests.HyperliquidTrades;

namespace Xarchive0.Api;

/// <summary>
/// Hyperliquid historical trade/fill data with full execution details. Data from April 2023.
/// </summary>
public sealed class HyperliquidTrades
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HyperliquidTrades(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Hyperliquid trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTradeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical trades (fills) for a coin within a time range. Includes full execution details like fees, PnL, and position direction. Data available from April 2023. History before 2025-03-22 comes from a capped per-user API backfill and is incomplete, especially for maker-side and high-volume activity.
    /// <para>
    /// <b>Pagination:</b> Use the <c>cursor</c> parameter with the value from the previous response's <c>next_cursor</c> for efficient pagination.
    /// </para>
    /// </remarks>
    public Task<ApiResponseTradeArray> GetHyperliquidTrades(GetHyperliquidTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/trades/{symbol}"),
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
            JsonResponse.Create<ApiResponseTradeArray>(),
            GetHyperliquidTradesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
