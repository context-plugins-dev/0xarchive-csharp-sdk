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
using Xarchive0.Requests.Hip3BuilderPerpsTrades;

namespace Xarchive0.Api;

/// <summary>
/// HIP-3 Builder Perps historical trade/fill data. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.trades</c> before choosing a time range.
/// </summary>
public sealed class Hip3BuilderPerpsTrades
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsTrades(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get recent HIP-3 trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTradeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3RecentTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the most recent trades for a HIP-3 Builder Perps coin, ordered by timestamp descending. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.trades</c> before relying on availability.
    /// </remarks>
    public Task<ApiResponseTradeArray> GetHip3RecentTrades(GetHip3RecentTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/trades/{symbol}/recent"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("limit", request.Limit), new Param("side", request.Side)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseTradeArray>(),
            GetHip3RecentTradesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTradeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3TradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical trades (fills) for a HIP-3 Builder Perps coin within a time range. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.trades</c> before choosing a time range.
    /// <para>
    /// <b>Pagination:</b> Use the <c>cursor</c> parameter with the value from the previous response's <c>next_cursor</c> for efficient pagination.
    /// </para>
    /// </remarks>
    public Task<ApiResponseTradeArray> GetHip3Trades(GetHip3TradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/trades/{symbol}"),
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
            GetHip3TradesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
