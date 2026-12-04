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
using Xarchive0.Requests.LighterOnRobinhoodChainOpenInterest;

namespace Xarchive0.Api;

/// <summary>
/// Lighter on Robinhood Chain open interest for perpetual markets from August 22, 2026 18:43 UTC.
/// </summary>
public sealed class LighterOnRobinhoodChainOpenInterest
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterOnRobinhoodChainOpenInterest(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get current Lighter on Robinhood Chain open interest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOpenInterest0XArchiveLighterOnRobinhoodChainOpenInterestApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrentRhLighterOpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest Lighter on Robinhood Chain open interest value for a perpetual market.
    /// </remarks>
    public Task<ApiResponseOpenInterest0XArchiveLighterOnRobinhoodChainOpenInterestApi> GetCurrentRhLighterOpenInterest(GetCurrentRhLighterOpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/openinterest/{symbol}/current"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOpenInterest0XArchiveLighterOnRobinhoodChainOpenInterestApi>(),
            GetCurrentRhLighterOpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter on Robinhood Chain open interest history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOpenInterestArray0XArchiveLighterOnRobinhoodChainOpenInterestApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterOpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical Lighter on Robinhood Chain open interest for a perpetual market. Data available from August 22, 2026 18:43 UTC.
    /// </remarks>
    public Task<ApiResponseOpenInterestArray0XArchiveLighterOnRobinhoodChainOpenInterestApi> GetRhLighterOpenInterest(GetRhLighterOpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/openinterest/{symbol}"),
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
            JsonResponse.Create<ApiResponseOpenInterestArray0XArchiveLighterOnRobinhoodChainOpenInterestApi>(),
            GetRhLighterOpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
