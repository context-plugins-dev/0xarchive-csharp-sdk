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
using Xarchive0.Requests.Hip3BuilderPerpsCandles;

namespace Xarchive0.Api;

/// <summary>
/// HIP-3 Builder Perps OHLCV candle data. Intervals: 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w. Coverage is symbol-specific; verify the selected market before choosing a time range.
/// </summary>
public sealed class Hip3BuilderPerpsCandles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsCandles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 OHLCV candles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCandleArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3CandlesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical OHLCV candle data aggregated from HIP-3 trades. Coverage is symbol-specific; verify the selected market before choosing a time range.
    /// <para>
    /// <b>Available Intervals:</b> 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w
    /// </para>
    /// <para>
    /// <b>Pagination:</b> Use the <c>cursor</c> parameter with the value from the previous response's <c>next_cursor</c> for efficient pagination.
    /// </para>
    /// </remarks>
    public Task<ApiResponseCandleArray> GetHip3Candles(GetHip3CandlesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/candles/{symbol}"),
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
            GetHip3CandlesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
