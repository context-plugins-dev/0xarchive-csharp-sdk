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
using Xarchive0.Requests.LighterOnRobinhoodChainFunding;

namespace Xarchive0.Api;

/// <summary>
/// Lighter on Robinhood Chain funding rate history for perpetual markets from August 22, 2026 18:43 UTC.
/// </summary>
public sealed class LighterOnRobinhoodChainFunding
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterOnRobinhoodChainFunding(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get current Lighter on Robinhood Chain funding rate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingRate0XArchiveLighterOnRobinhoodChainFundingApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrentRhLighterFundingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest Lighter on Robinhood Chain funding rate for a perpetual market. <c>funding_rate</c> is a fractional, non-annualized decimal, not percentage points.
    /// </remarks>
    public Task<ApiResponseFundingRate0XArchiveLighterOnRobinhoodChainFundingApi> GetCurrentRhLighterFunding(GetCurrentRhLighterFundingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/funding/{symbol}/current"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseFundingRate0XArchiveLighterOnRobinhoodChainFundingApi>(),
            GetCurrentRhLighterFundingError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter on Robinhood Chain funding rate history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingRateArray0XArchiveLighterOnRobinhoodChainFundingApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterFundingHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical Lighter on Robinhood Chain funding rates for a perpetual market. <c>funding_rate</c> is a fractional, non-annualized decimal, not percentage points. Data available from August 22, 2026 18:43 UTC.
    /// </remarks>
    public Task<ApiResponseFundingRateArray0XArchiveLighterOnRobinhoodChainFundingApi> GetRhLighterFundingHistory(GetRhLighterFundingHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/funding/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("interval", request.Interval),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseFundingRateArray0XArchiveLighterOnRobinhoodChainFundingApi>(),
            GetRhLighterFundingHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
