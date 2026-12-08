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
using Xarchive0.Requests.Hip3BuilderPerpsOpenInterest;

namespace Xarchive0.Api;

/// <summary>
/// HIP-3 Builder Perps historical open interest data. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.oi</c> before choosing a time range.
/// </summary>
public sealed class Hip3BuilderPerpsOpenInterest
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsOpenInterest(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get current HIP-3 open interest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOpenInterest"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrentHip3OpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest open interest value for a HIP-3 Builder Perps coin. Availability is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.oi</c> before relying on the route.
    /// </remarks>
    public Task<ApiResponseOpenInterest> GetCurrentHip3OpenInterest(GetCurrentHip3OpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/openinterest/{symbol}/current"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOpenInterest>(),
            GetCurrentHip3OpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 open interest history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOpenInterestArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3OpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical open interest data for a HIP-3 Builder Perps coin. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.oi</c> before choosing a time range.
    /// </remarks>
    public Task<ApiResponseOpenInterestArray> GetHip3OpenInterest(GetHip3OpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/openinterest/{symbol}"),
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
            JsonResponse.Create<ApiResponseOpenInterestArray>(),
            GetHip3OpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
