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
using Xarchive0.Requests.DataQuality;

namespace Xarchive0.Api;

/// <summary>
/// Data quality monitoring: system status, coverage, incidents, latency, and SLA metrics.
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
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CoverageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataQualityCoverageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get data coverage summary for supported venue families, including earliest/latest data, record counts, and completeness. Note: May take 30-60 seconds on first request (results are cached server-side for 5 minutes).
    /// </remarks>
    public Task<CoverageResponse> GetDataQualityCoverage(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/coverage"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CoverageResponse>(),
            GetDataQualityCoverageError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get system status
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataQualityStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get overall system health status including per-exchange and per-data-type status.
    /// </remarks>
    public Task<StatusResponse> GetDataQualityStatus(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/status"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StatusResponse>(),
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ExchangeCoverageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetExchangeCoverageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get data coverage for a specific exchange. Note: May take 30-60 seconds on first request (results are cached server-side for 5 minutes).
    /// </remarks>
    public Task<ExchangeCoverageResponse> GetExchangeCoverage(GetExchangeCoverageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/coverage/{exchange}"),
            [new TemplateParam("exchange", request.Exchange)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ExchangeCoverageResponse>(),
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Incident"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIncidentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a specific incident by ID.
    /// </remarks>
    public Task<Incident> GetIncident(GetIncidentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/incidents/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Incident>(),
            GetIncidentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get latency metrics
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LatencyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLatencyMetricsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get current latency metrics for supported venue families including WebSocket, REST API, and data freshness.
    /// </remarks>
    public Task<LatencyResponse> GetLatencyMetrics(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/latency"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LatencyResponse>(),
            GetLatencyMetricsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get SLA metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SlaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSlaMetricsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get SLA compliance metrics for a specific month including uptime, completeness, and latency targets vs actuals.
    /// </remarks>
    public Task<SlaResponse> GetSlaMetrics(GetSlaMetricsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/sla"),
            [],
            [new Param("year", request.Year), new Param("month", request.Month)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SlaResponse>(),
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SymbolCoverageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSymbolCoverageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get data coverage for a specific symbol on an exchange, including gap detection showing periods where data may be missing. Supports optional <c>from</c>/<c>to</c> query params (Unix ms) to bound the gap detection window (default: last 30 days). Returns empirical data cadence when sufficient data is available. Historical coverage uses hour-level granularity. Note: May take 30-60 seconds on first request (gap detection results are cached server-side for 1 hour).
    /// </remarks>
    public Task<SymbolCoverageResponse> GetSymbolCoverage(GetSymbolCoverageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-quality/coverage/{exchange}/{symbol}"),
            [new TemplateParam("exchange", request.Exchange), new TemplateParam("symbol", request.Symbol)],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SymbolCoverageResponse>(),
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IncidentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIncidentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List data quality incidents with filtering and pagination.
    /// </remarks>
    public Task<IncidentsResponse> ListIncidents(ListIncidentsRequest request,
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
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IncidentsResponse>(),
            ListIncidentsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
