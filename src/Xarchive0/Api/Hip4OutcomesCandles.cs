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
using Xarchive0.Requests.Hip4OutcomesCandles;

namespace Xarchive0.Api;

/// <summary>
/// OHLCV candles for HIP-4 outcome sides. Prices are implied probabilities (0..1); quote_volume in USDH.
/// </summary>
public sealed class Hip4OutcomesCandles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip4OutcomesCandles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-4 OHLCV candles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCandleArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4CandlesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Historical OHLCV candle data for a HIP-4 outcome side, aggregated from archived HIP-4 trade data. Coverage begins 2026-05-02 (HIP-4 mainnet launch).
    /// <para>
    /// <b>Note on HIP-4 prices:</b> HIP-4 prices are implied probabilities (0..1), not USD. <c>quote_volume</c> is denominated in USDH (the collateral). The OHLCV shape is identical to perp candles so SDKs work unchanged.
    /// </para>
    /// <para>
    /// <b>Available Intervals:</b> 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w
    /// </para>
    /// <para>
    /// <b>Pagination:</b> Use the <c>cursor</c> parameter with the value from the previous response's <c>next_cursor</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResponseCandleArray> GetHip4Candles(GetHip4CandlesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/candles/{symbol}"),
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
            GetHip4CandlesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
