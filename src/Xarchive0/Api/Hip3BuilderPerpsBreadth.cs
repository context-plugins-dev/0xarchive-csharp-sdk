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
using Xarchive0.Requests.Hip3BuilderPerpsBreadth;

namespace Xarchive0.Api;

/// <summary>
/// HIP-3 market breadth: the percentage of eligible instruments above their current UTC-session VWAP (every plan), and above their n-day moving average (Build, Pro, Scale and Enterprise plans).
/// </summary>
public sealed class Hip3BuilderPerpsBreadth
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsBreadth(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 breadth above the moving average history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMaBreadthReadingArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3BreadthAboveMaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the share of HIP-3 perps above their n-day moving average, bucket by bucket, with the quartiles of how far above or below they are. <c>n</c> is required: 5, 20, 50 or 200. Method <c>ma-breadth/1</c>: every perp HIP-3 builders have listed is a candidate from its first one-minute candle on. A candidate's price is its last one-minute close before the reading; one with no close in the 24 hours before is excluded as <c>excluded_stale_price</c>, which is where a delisted perp is counted. Its average is the mean of its daily closes (each UTC day's last one-minute close, carried through a day without one) over the n UTC days before the reading's day; a younger perp is excluded as <c>excluded_short_history</c>. <c>value_pct</c> and <c>distance</c> are null when nothing is eligible, never 0. <c>coverage_ratio</c> depends on n and falls as perps delist: it is not a data-quality measure and is not comparable with breadth above session VWAP. Included with the Build, Pro, Scale and Enterprise plans. A key on another plan receives 403 <c>forbidden</c> naming the dataset, the plans that include it and where to upgrade, and is not charged.
    /// <para>
    /// <b>Coverage:</b> each n starts on its own date: n = 5 from 2025-12-27, n = 20 from 2026-01-11, n = 50 from 2026-02-10 and n = 200 from 2026-07-10, each at 00:00 UTC. A window that ends before its n's start is empty with <c>meta.coverage_from</c> and <c>meta.notice</c>; a window that straddles it is served from it.
    /// </para>
    /// <para>
    /// <b>Buckets:</b> each bucket carries its last reading, as of its end (<c>calculated_at</c>); the bucket still forming carries the reading as of the newest settled minute, about 4 minutes before now. Percentages are never averaged across buckets. Buckets open on UTC epoch boundaries (<c>1d</c> is the UTC day).
    /// </para>
    /// <para>
    /// <b>Pagination:</b> a page holds up to <c>limit</c> buckets whose open is in <c>[start, end]</c>, oldest first. Set both <c>start</c> and <c>end</c> when paging, because the default window moves with the clock, and pass <c>meta.next_cursor</c> back with the other parameters unchanged until <c>meta.has_more</c> is <c>false</c>. The cursor is opaque and is not a <c>calculated_at</c> value.
    /// </para>
    /// <para>
    /// <b>Finality:</b> <c>is_final</c> is true once every candle the reading uses is final; such a reading changes only if those candles are rebuilt.
    /// </para>
    /// <para>
    /// <b>Credits:</b> 1 credit per request.
    /// </para>
    /// </remarks>
    public Task<ApiResponseMaBreadthReadingArray> GetHip3BreadthAboveMa(GetHip3BreadthAboveMaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/breadth/above-ma"),
            [],
            [
                new Param("n", request.N),
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("interval", request.Interval),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseMaBreadthReadingArray>(),
            GetHip3BreadthAboveMaError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get current HIP-3 breadth above the moving average
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMaBreadthReading"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3BreadthAboveMaCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the newest one-minute reading of the share of HIP-3 perps above their n-day moving average, as of the newest settled minute, about 4 minutes before now. It takes <c>n</c> only and answers 400 <c>invalid_parameter</c> for any window parameter; use the history route for a window. <c>n</c> is required: 5, 20, 50 or 200. Method <c>ma-breadth/1</c>: every perp HIP-3 builders have listed is a candidate from its first one-minute candle on. A candidate's price is its last one-minute close before the reading; one with no close in the 24 hours before is excluded as <c>excluded_stale_price</c>, which is where a delisted perp is counted. Its average is the mean of its daily closes (each UTC day's last one-minute close, carried through a day without one) over the n UTC days before the reading's day; a younger perp is excluded as <c>excluded_short_history</c>. <c>value_pct</c> and <c>distance</c> are null when nothing is eligible, never 0. <c>coverage_ratio</c> depends on n and falls as perps delist: it is not a data-quality measure and is not comparable with breadth above session VWAP. Included with the Build, Pro, Scale and Enterprise plans. A key on another plan receives 403 <c>forbidden</c> naming the dataset, the plans that include it and where to upgrade, and is not charged.
    /// <para>
    /// <b>Coverage:</b> each n starts on its own date: n = 5 from 2025-12-27, n = 20 from 2026-01-11, n = 50 from 2026-02-10 and n = 200 from 2026-07-10, each at 00:00 UTC.
    /// </para>
    /// <para>
    /// <b>Credits:</b> 1 credit per request.
    /// </para>
    /// </remarks>
    public Task<ApiResponseMaBreadthReading> GetHip3BreadthAboveMaCurrent(GetHip3BreadthAboveMaCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/breadth/above-ma/current"),
            [],
            [new Param("n", request.N)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseMaBreadthReading>(),
            GetHip3BreadthAboveMaCurrentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 breadth above session VWAP history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseBreadthSnapshotArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3BreadthAboveVwapError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical aggregate HIP-3 breadth snapshots. Each row reports the percentage of eligible instruments above their current UTC-session VWAP and its auditable counts. Eligibility excludes instruments with no session volume or a last completed candle older than 5 minutes, so coverage varies by market hours. <c>start</c> and <c>end</c> are Unix timestamps in milliseconds. If omitted, <c>start</c> defaults independently to now minus 24 hours and <c>end</c> defaults to now; the start default is not derived from a supplied <c>end</c>. The optional <c>interval</c> downsamples by selecting the last stored snapshot in each bucket; percentages are never averaged because the denominator can vary. The optional <c>cursor</c> is an epoch-millisecond timestamp from <c>meta.next_cursor</c> and is exclusive. Validated snapshots are stored every minute when the calculation passes its invariants; failed or invalid calculations do not create a row. <c>calculated_at</c> is the UTC cutoff used to calculate each validated snapshot, not a source-freshness guarantee. HIP-3 history begins 2026-08-28; there is no pre-launch history.
    /// </remarks>
    public Task<ApiResponseBreadthSnapshotArray> GetHip3BreadthAboveVwap(GetHip3BreadthAboveVwapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/breadth/above-vwap"),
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
            JsonResponse.Create<ApiResponseBreadthSnapshotArray>(),
            GetHip3BreadthAboveVwapError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get current HIP-3 breadth above session VWAP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseBreadthSnapshot"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3BreadthAboveVwapCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest validated aggregate percentage of eligible HIP-3 instruments trading above their current UTC-session VWAP. Each instrument contributes one vote; VWAP uses candle quote volume divided by base volume and compares the last completed 1-minute candle close. The session resets at 00:00 UTC. Instruments with no session volume or a last completed candle older than 5 minutes are excluded, so coverage varies by market hours. <c>value_pct</c> is null when no instruments are eligible, never 0. HIP-3 <c>namespaces</c> maps are keyed by builder namespace when counts are nonzero; this route is aggregate-only and does not expose per-symbol VWAPs. Validated snapshots are stored every minute when the calculation passes its invariants; failed or invalid calculations do not create a row. <c>calculated_at</c> is the UTC cutoff used to calculate the validated snapshot, not a source-freshness guarantee. HIP-3 history begins 2026-08-28; there is no pre-launch history.
    /// </remarks>
    public Task<ApiResponseBreadthSnapshot> GetHip3BreadthAboveVwapCurrent(GetHip3BreadthAboveVwapCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/breadth/above-vwap/current"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseBreadthSnapshot>(),
            GetHip3BreadthAboveVwapCurrentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
