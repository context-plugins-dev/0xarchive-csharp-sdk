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
using Xarchive0.Requests.Hip3BuilderPerpsFunding;

namespace Xarchive0.Api;

/// <summary>
/// HIP-3 Builder Perps funding rate history. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.funding</c> before choosing a time range.
/// </summary>
public sealed class Hip3BuilderPerpsFunding
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsFunding(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get current HIP-3 funding rate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingRate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrentHip3FundingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest funding rate for a HIP-3 Builder Perps coin. Availability is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.funding</c> before relying on the route.
    /// </remarks>
    public Task<ApiResponseFundingRate> GetCurrentHip3Funding(GetCurrentHip3FundingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/funding/{symbol}/current"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseFundingRate>(),
            GetCurrentHip3FundingError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 funding rate history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingRateArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3FundingHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical funding rates for a HIP-3 Builder Perps coin. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.funding</c> before choosing a time range.
    /// </remarks>
    public Task<ApiResponseFundingRateArray> GetHip3FundingHistory(GetHip3FundingHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/funding/{symbol}"),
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
            GetHip3FundingHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
