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
using Xarchive0.Requests.HyperliquidSpotCandles;

namespace Xarchive0.Api;

/// <summary>
/// OHLCV candles for spot pairs (1m base, rolled up on demand).
/// </summary>
public sealed class HyperliquidSpotCandles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HyperliquidSpotCandles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get spot OHLCV candles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCandleArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSpotCandlesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Historical OHLCV candle data for a Hyperliquid spot pair, aggregated from archived spot trade data. Coverage matches archived spot trade history, beginning 2025-03-22.
    /// <para>
    /// <b>Available Intervals:</b> 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w
    /// </para>
    /// <para>
    /// <b>Pagination:</b> Use the <c>cursor</c> parameter with the value from the previous response's <c>next_cursor</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResponseCandleArray> GetSpotCandles(GetSpotCandlesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/spot/candles/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("interval", request.Interval),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCandleArray>(),
            GetSpotCandlesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
