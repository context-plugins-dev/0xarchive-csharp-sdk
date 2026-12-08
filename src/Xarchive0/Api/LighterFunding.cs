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
using Xarchive0.Requests.LighterFunding;

namespace Xarchive0.Api;

/// <summary>
/// Lighter funding rate history. Data from August 2025.
/// </summary>
public sealed class LighterFunding
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterFunding(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get current Lighter funding rate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingRate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrentLighterFundingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest Lighter funding rate for a coin. <c>funding_rate</c> is a fractional, non-annualized decimal, not percentage points.
    /// </remarks>
    public Task<ApiResponseFundingRate> GetCurrentLighterFunding(GetCurrentLighterFundingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/funding/{symbol}/current"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseFundingRate>(),
            GetCurrentLighterFundingError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter funding rate history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingRateArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterFundingHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical Lighter funding rates. <c>funding_rate</c> is a fractional, non-annualized decimal, not percentage points. Data available from August 2025.
    /// </remarks>
    public Task<ApiResponseFundingRateArray> GetLighterFundingHistory(GetLighterFundingHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/funding/{symbol}"),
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
            JsonResponse.Create<ApiResponseFundingRateArray>(),
            GetLighterFundingHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
