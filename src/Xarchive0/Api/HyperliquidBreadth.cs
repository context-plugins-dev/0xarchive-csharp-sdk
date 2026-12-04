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
using Xarchive0.Requests.HyperliquidBreadth;

namespace Xarchive0.Api;

/// <summary>
/// Hyperliquid core perpetual breadth snapshots: percentage of eligible instruments trading above their current UTC-session VWAP. Core perpetual namespace maps are always empty.
/// </summary>
public sealed class HyperliquidBreadth
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HyperliquidBreadth(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Hyperliquid breadth above session VWAP history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseBreadthSnapshotArray0XArchiveHyperliquidBreadthApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBreadthAboveVwapError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical aggregate Hyperliquid core perpetual breadth snapshots. Each row reports the percentage of eligible instruments above their current UTC-session VWAP and its auditable counts. Eligibility excludes instruments with no session volume or a last completed candle older than 5 minutes. Coverage reflects per-instrument eligibility at the calculation cutoff. <c>start</c> and <c>end</c> are Unix timestamps in milliseconds. If omitted, <c>start</c> defaults independently to now minus 24 hours and <c>end</c> defaults to now; the start default is not derived from a supplied <c>end</c>. The optional <c>interval</c> downsamples by selecting the last stored snapshot in each bucket; percentages are never averaged because the denominator can vary. The optional <c>cursor</c> is an epoch-millisecond timestamp from <c>meta.next_cursor</c> and is exclusive. Validated snapshots are stored every minute when the calculation passes its invariants; failed or invalid calculations do not create a row. <c>calculated_at</c> is the UTC cutoff used to calculate each validated snapshot, not a source-freshness guarantee. Core history begins 2026-08-24; values before 2026-08-31 13:43 UTC were recomputed from canonical settled candles with a point-in-time registry, not synthesized. <c>counts.candidates</c> is the cumulative candidate universe considered at each cutoff, not a fixed inventory and not guaranteed to increase monotonically in historical data.
    /// </remarks>
    public Task<ApiResponseBreadthSnapshotArray0XArchiveHyperliquidBreadthApi> GetBreadthAboveVwap(GetBreadthAboveVwapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/breadth/above-vwap"),
            [],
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
            JsonResponse.Create<ApiResponseBreadthSnapshotArray0XArchiveHyperliquidBreadthApi>(),
            GetBreadthAboveVwapError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get current Hyperliquid breadth above session VWAP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseBreadthSnapshot0XArchiveHyperliquidBreadthApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBreadthAboveVwapCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest validated aggregate percentage of eligible Hyperliquid core perpetual instruments trading above their current UTC-session VWAP. Each instrument contributes one vote; VWAP uses candle quote volume divided by base volume and compares the last completed 1-minute candle close. The session resets at 00:00 UTC. Instruments with no session volume or a last completed candle older than 5 minutes are excluded. Coverage reflects per-instrument eligibility at the calculation cutoff. <c>value_pct</c> is null when no instruments are eligible, never 0. Core perpetual responses always return empty <c>namespaces</c> maps; this route is aggregate-only and does not expose per-symbol VWAPs. Validated snapshots are stored every minute when the calculation passes its invariants; failed or invalid calculations do not create a row. <c>calculated_at</c> is the UTC cutoff used to calculate the validated snapshot, not a source-freshness guarantee. Core history begins 2026-08-24; values before 2026-08-31 13:43 UTC were recomputed from canonical settled candles with a point-in-time registry, not synthesized.
    /// </remarks>
    public Task<ApiResponseBreadthSnapshot0XArchiveHyperliquidBreadthApi> GetBreadthAboveVwapCurrent(GetBreadthAboveVwapCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/breadth/above-vwap/current"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseBreadthSnapshot0XArchiveHyperliquidBreadthApi>(),
            GetBreadthAboveVwapCurrentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
