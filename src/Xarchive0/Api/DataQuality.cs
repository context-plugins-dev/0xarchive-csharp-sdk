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
using Xarchive0.Models.AnyOf;
using Xarchive0.Requests.DataQuality;

namespace Xarchive0.Api;

/// <summary>
/// Data quality monitoring: system status, coverage, incidents, latency, and SLA metrics. Every data quality route requires an API key.
/// </summary>
public sealed class DataQuality
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataQuality(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get coverage summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1DataQualityCoverageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataQualityCoverageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get data coverage summary for supported venue families, including earliest/latest data, record counts, and completeness. Note: May take 30-60 seconds on first request (results are cached server-side for 5 minutes). Without <c>0xArchive-Version</c> the body is the route's own object plus <c>success</c> and <c>meta.request_id</c>; with <c>0xArchive-Version: 2026-10-01</c> it is the standard envelope with that object under <c>data</c>.
    /// </remarks>
    public Task<V1DataQualityCoverageResponse> GetDataQualityCoverage(GetDataQualityCoverageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/coverage"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1DataQualityCoverageResponse>(),
            GetDataQualityCoverageError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get system status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1DataQualityStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataQualityStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get overall system health status including per-exchange and per-data-type status. Without <c>0xArchive-Version</c> the body is the route's own object plus <c>success</c> and <c>meta.request_id</c>; with <c>0xArchive-Version: 2026-10-01</c> it is the standard envelope with that object under <c>data</c>.
    /// </remarks>
    public Task<V1DataQualityStatusResponse> GetDataQualityStatus(GetDataQualityStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/status"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1DataQualityStatusResponse>(),
            GetDataQualityStatusError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get exchange coverage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1DataQualityCoverageResponseGetExchangeCoverage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetExchangeCoverageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get data coverage for a specific exchange. Note: May take 30-60 seconds on first request (results are cached server-side for 5 minutes). Without <c>0xArchive-Version</c> the body is the route's own object plus <c>success</c> and <c>meta.request_id</c>; with <c>0xArchive-Version: 2026-10-01</c> it is the standard envelope with that object under <c>data</c>.
    /// </remarks>
    public Task<V1DataQualityCoverageResponseGetExchangeCoverage> GetExchangeCoverage(GetExchangeCoverageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/coverage/{exchange}"),
            [new TemplateParam("exchange", request.Exchange)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1DataQualityCoverageResponseGetExchangeCoverage>(),
            GetExchangeCoverageError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get incident
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1DataQualityIncidentsResponseGetIncident"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIncidentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a specific incident by ID. Without <c>0xArchive-Version</c> the body is the route's own object plus <c>success</c> and <c>meta.request_id</c>; with <c>0xArchive-Version: 2026-10-01</c> it is the standard envelope with that object under <c>data</c>.
    /// </remarks>
    public Task<V1DataQualityIncidentsResponseGetIncident> GetIncident(GetIncidentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/incidents/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1DataQualityIncidentsResponseGetIncident>(),
            GetIncidentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get latency metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1DataQualityLatencyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLatencyMetricsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get current latency metrics for supported venue families including WebSocket, REST API, and data freshness. Without <c>0xArchive-Version</c> the body is the route's own object plus <c>success</c> and <c>meta.request_id</c>; with <c>0xArchive-Version: 2026-10-01</c> it is the standard envelope with that object under <c>data</c>.
    /// </remarks>
    public Task<V1DataQualityLatencyResponse> GetLatencyMetrics(GetLatencyMetricsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/latency"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1DataQualityLatencyResponse>(),
            GetLatencyMetricsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get account positions freshness
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePositionsFreshnessArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPositionsFreshnessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Freshness of each account positions product: latest live and hourly snapshots, live age, and how far the change log is built and final. Lighter on Robinhood Chain is listed once its positions routes are public.
    /// </remarks>
    public Task<ApiResponsePositionsFreshnessArray> GetPositionsFreshness(GetPositionsFreshnessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/positions"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponsePositionsFreshnessArray>(),
            GetPositionsFreshnessError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get SLA metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1DataQualitySlaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSlaMetricsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get SLA compliance metrics for a specific month including uptime, completeness, and latency targets vs actuals. Without <c>0xArchive-Version</c> the body is the route's own object plus <c>success</c> and <c>meta.request_id</c>; with <c>0xArchive-Version: 2026-10-01</c> it is the standard envelope with that object under <c>data</c>.
    /// </remarks>
    public Task<V1DataQualitySlaResponse> GetSlaMetrics(GetSlaMetricsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/sla"),
            [],
            [new Param("year", request.Year), new Param("month", request.Month)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1DataQualitySlaResponse>(),
            GetSlaMetricsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get symbol coverage with gaps
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1DataQualityCoverageResponseGetSymbolCoverage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSymbolCoverageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get data coverage for a specific symbol on an exchange, including gap detection showing periods where data may be missing. Supports optional <c>from</c>/<c>to</c> query params (Unix ms) to bound the gap detection window (default: last 30 days). Returns empirical data cadence when sufficient data is available. Historical coverage uses hour-level granularity. Note: May take 30-60 seconds on first request (gap detection results are cached server-side for 1 hour). Without <c>0xArchive-Version</c> the body is the route's own object plus <c>success</c> and <c>meta.request_id</c>; with <c>0xArchive-Version: 2026-10-01</c> it is the standard envelope with that object under <c>data</c>.
    /// </remarks>
    public Task<V1DataQualityCoverageResponseGetSymbolCoverage> GetSymbolCoverage(GetSymbolCoverageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/coverage/{exchange}/{symbol}"),
            [new TemplateParam("exchange", request.Exchange), new TemplateParam("symbol", request.Symbol)],
            [new Param("from", request.From), new Param("to", request.To)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1DataQualityCoverageResponseGetSymbolCoverage>(),
            GetSymbolCoverageError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List incidents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1DataQualityIncidentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIncidentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List data quality incidents with filtering and pagination. Without <c>0xArchive-Version</c> the body is the route's own object plus <c>success</c> and <c>meta.request_id</c>; with <c>0xArchive-Version: 2026-10-01</c> it is the standard envelope with that object under <c>data</c>.
    /// </remarks>
    public Task<V1DataQualityIncidentsResponse> ListIncidents(ListIncidentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/incidents"),
            [],
            [
                new Param("status", request.Status),
                new Param("exchange", request.Exchange),
                new Param("since", request.Since),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1DataQualityIncidentsResponse>(),
            ListIncidentsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
