using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xarchive0.Core;
using Xarchive0.Core.Authentication;
using Xarchive0.Core.ErrorResponse;
using Xarchive0.Core.Exceptions;
using Xarchive0.Core.Models;
using Xarchive0.Core.Request;
using Xarchive0.Core.Response;
using Xarchive0.Errors;
using Xarchive0.Models;
using Xarchive0.Models.AnyOf;
using Xarchive0.Requests.SystemApi;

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
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1StatusCoverageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPublicCoverageStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the public coverage summary used by status and discovery surfaces. Response is cached by the API for five minutes. This no-auth public utility route reuses the data-quality coverage shape and is not a legacy alias. Without <c>0xArchive-Version</c> the body is the route's own object plus <c>success</c> and <c>meta.request_id</c>; with <c>0xArchive-Version: 2026-10-01</c> it is the standard envelope with that object under <c>data</c>.
    /// </remarks>
    public Task<V1StatusCoverageResponse> GetPublicCoverageStatus(GetPublicCoverageStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/status/coverage"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1StatusCoverageResponse>(),
            GetPublicCoverageStatusError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get public incident
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1StatusIncidentsResponseGetPublicIncident"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPublicIncidentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get one data incident by ID for status pages and monitors. No API key is needed and no credits are used. Responses may be cached for up to 60 seconds. The body is always the standard envelope, with the same object as <c>/v1/data-quality/incidents/{id}</c> under <c>data</c>.
    /// </remarks>
    public Task<V1StatusIncidentsResponseGetPublicIncident> GetPublicIncident(GetPublicIncidentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/status/incidents/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1StatusIncidentsResponseGetPublicIncident>(),
            GetPublicIncidentError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get public API stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPublicStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get lightweight public statistics used by website/product surfaces. This is a no-auth public utility route, not a legacy alias.
    /// </remarks>
    public Task<StatsResponse> GetPublicStats(GetPublicStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/stats"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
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
    /// List capabilities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseCapabilityArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCapabilitiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// What each venue serves: one row per venue and datatype, with its REST routes, WebSocket channels, whether it streams live and replays history, the first served instant, cadence, page limit and accepted intervals. It is the source for coverage tables and channel lists; <c>/v1/symbols</c> gives per-symbol coverage. Public: no API key and no credits. Cached for five minutes. L4 and full-depth WebSocket replay is bulk (speed is ignored) and single-channel only; the <c>notes</c> of those rows say so.
    /// </remarks>
    public Task<ApiResponseCapabilityArray> ListCapabilities(ListCapabilitiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/capabilities"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseCapabilityArray>(),
            ListCapabilitiesError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List public incidents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1StatusIncidentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPublicIncidentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List recent data incidents for status pages and monitors, newest first. No API key is needed and no credits are used. Responses may be cached for up to 60 seconds. The body is always the standard envelope, with the same object as <c>/v1/data-quality/incidents</c> under <c>data</c>. Read-only: use <c>/v1/data-quality/incidents</c> for filtering by exchange or time and for paging.
    /// </remarks>
    public Task<V1StatusIncidentsResponse> ListPublicIncidents(ListPublicIncidentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/status/incidents"),
            [],
            [new Param("status", request.Status), new Param("limit", request.Limit)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1StatusIncidentsResponse>(),
            ListPublicIncidentsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List public symbols
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1SymbolsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSymbolsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the public market symbol universe across supported 0xArchive venue families. This no-auth feed powers website discovery and can be used before choosing a venue-specific route. It is a public utility route, not a legacy alias. The unfiltered list is large because every HIP-4 outcome side is an entry; pass <c>exchange</c> to list only the venues you need. Without <c>0xArchive-Version</c> the entries are under <c>symbols</c>; with <c>0xArchive-Version: 2026-10-01</c> the body is the standard envelope with the entries under <c>data</c>.
    /// </remarks>
    public Task<V1SymbolsResponse> ListSymbols(ListSymbolsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/symbols"),
            [],
            [new Param("exchange", request.Exchange, SerializationFormat.Csv)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1SymbolsResponse>(),
            ListSymbolsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
