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
using Xarchive0.Requests.LighterOnRobinhoodChainConvenience;

namespace Xarchive0.Api;

/// <summary>
/// Lighter on Robinhood Chain convenience endpoints: freshness, summary, and price history.
/// </summary>
public sealed class LighterOnRobinhoodChainConvenience
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterOnRobinhoodChainConvenience(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Lighter on Robinhood Chain data freshness
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCoinFreshness0XArchiveLighterOnRobinhoodChainConvenienceApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterFreshnessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check when data was last updated for each data type for one Lighter on Robinhood Chain market.
    /// </remarks>
    public Task<ApiResponseCoinFreshness0XArchiveLighterOnRobinhoodChainConvenienceApi> GetRhLighterFreshness(GetRhLighterFreshnessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/freshness/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCoinFreshness0XArchiveLighterOnRobinhoodChainConvenienceApi>(),
            GetRhLighterFreshnessError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter on Robinhood Chain price history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePriceSnapshotArray0XArchiveLighterOnRobinhoodChainConvenienceApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterPriceHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Lighter on Robinhood Chain mark and oracle price history. Lightweight projection of open interest data returning only price fields, from August 22, 2026 18:43 UTC.
    /// </remarks>
    public Task<ApiResponsePriceSnapshotArray0XArchiveLighterOnRobinhoodChainConvenienceApi> GetRhLighterPriceHistory(GetRhLighterPriceHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/prices/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("interval", request.Interval),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponsePriceSnapshotArray0XArchiveLighterOnRobinhoodChainConvenienceApi>(),
            GetRhLighterPriceHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter on Robinhood Chain market summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCoinSummary0XArchiveLighterOnRobinhoodChainConvenienceApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a combined Lighter on Robinhood Chain market summary including price, funding, and open interest in a single call.
    /// </remarks>
    public Task<ApiResponseCoinSummary0XArchiveLighterOnRobinhoodChainConvenienceApi> GetRhLighterSummary(GetRhLighterSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/summary/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCoinSummary0XArchiveLighterOnRobinhoodChainConvenienceApi>(),
            GetRhLighterSummaryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
