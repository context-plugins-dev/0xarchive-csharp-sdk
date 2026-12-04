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
/// HIP-3 market breadth snapshots: percentage of eligible instruments trading above their current UTC-session VWAP.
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
    /// Get HIP-3 breadth above session VWAP history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseBreadthSnapshotArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3BreadthAboveVwapError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical aggregate HIP-3 breadth snapshots. Each row reports the percentage of eligible instruments above their current UTC-session VWAP and its auditable counts. Eligibility excludes instruments with no session volume or a last completed candle older than 5 minutes, so coverage varies by market hours. <c>start</c> and <c>end</c> are Unix timestamps in milliseconds and default to the last 24 hours. The optional <c>interval</c> downsamples by selecting the last stored snapshot in each bucket; percentages are never averaged because the denominator can vary. The optional <c>cursor</c> is an epoch-millisecond timestamp from <c>meta.next_cursor</c> and is exclusive. Snapshots are written every minute. Data collection begins August 28, 2026.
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
            [],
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
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseBreadthSnapshot"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3BreadthAboveVwapCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest aggregate percentage of eligible HIP-3 instruments trading above their current UTC-session VWAP. Each instrument contributes one vote; VWAP uses candle quote volume divided by base volume and compares the last completed 1-minute candle close. The session resets at 00:00 UTC. Instruments with no session volume or a last completed candle older than 5 minutes are excluded, so coverage varies by market hours. <c>value_pct</c> is null when no instruments are eligible, never 0. This route is aggregate-only and does not expose per-symbol VWAPs. Snapshots are written every minute. Data collection begins August 28, 2026.
    /// </remarks>
    public Task<ApiResponseBreadthSnapshot> GetHip3BreadthAboveVwapCurrent(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/breadth/above-vwap/current"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseBreadthSnapshot>(),
            GetHip3BreadthAboveVwapCurrentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
