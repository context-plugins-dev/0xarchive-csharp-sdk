using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xarchive0.Core;
using Xarchive0.Core.Authentication;
using Xarchive0.Core.ErrorResponse;
using Xarchive0.Core.Exceptions;
using Xarchive0.Core.Request;
using Xarchive0.Core.Response;
using Xarchive0.Errors;
using Xarchive0.Models;

namespace Xarchive0.Api;

/// <summary>
/// Health checks and system status
/// </summary>
public sealed class SystemApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal SystemApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get public coverage status
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CoverageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPublicCoverageStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the public coverage summary used by status and discovery surfaces. Response is cached by the API for five minutes. This no-auth public utility route reuses the data-quality coverage shape and is not a legacy alias.
    /// </remarks>
    public Task<CoverageResponse> GetPublicCoverageStatus(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/status/coverage"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CoverageResponse>(),
            GetPublicCoverageStatusError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get public API stats
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPublicStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get lightweight public statistics used by website/product surfaces. This is a no-auth public utility route, not a legacy alias.
    /// </remarks>
    public Task<StatsResponse> GetPublicStats(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/stats"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StatsResponse>(),
            GetPublicStatsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Health check
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="HealthResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check API health status. No authentication required.
    /// </remarks>
    public Task<HealthResponse> HealthCheck(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/health"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<HealthResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List public symbols
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SymbolsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSymbolsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the public market symbol universe across supported 0xArchive venue families. This no-auth feed powers website discovery and can be used before choosing a venue-specific route. It is a public utility route, not a legacy alias.
    /// </remarks>
    public Task<SymbolsResponse> ListSymbols(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/symbols"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SymbolsResponse>(),
            ListSymbolsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
