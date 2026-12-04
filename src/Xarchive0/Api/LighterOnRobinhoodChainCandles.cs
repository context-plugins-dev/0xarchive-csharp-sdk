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
using Xarchive0.Requests.LighterOnRobinhoodChainCandles;

namespace Xarchive0.Api;

/// <summary>
/// Lighter on Robinhood Chain OHLCV candles derived from canonical trades from June 26, 2026. Intervals: 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w. The route answers with an error until candles are enabled for this deployment.
/// </summary>
public sealed class LighterOnRobinhoodChainCandles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterOnRobinhoodChainCandles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Lighter on Robinhood Chain OHLCV candles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCandleArray0XArchiveLighterOnRobinhoodChainCandlesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterCandlesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Lighter on Robinhood Chain OHLCV candles derived from canonical trades, from June 26, 2026. Supports intervals from 1 minute to 1 week. Until candles are enabled for this deployment the route answers with an error instead of empty data.
    /// <para>
    /// <b>Available Intervals:</b> 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w
    /// </para>
    /// <para>
    /// <b>Pagination:</b> Use the <c>cursor</c> parameter with the value from the previous response's <c>next_cursor</c> for efficient pagination.
    /// </para>
    /// </remarks>
    public Task<ApiResponseCandleArray0XArchiveLighterOnRobinhoodChainCandlesApi> GetRhLighterCandles(GetRhLighterCandlesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/candles/{symbol}"),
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
            JsonResponse.Create<ApiResponseCandleArray0XArchiveLighterOnRobinhoodChainCandlesApi>(),
            GetRhLighterCandlesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
