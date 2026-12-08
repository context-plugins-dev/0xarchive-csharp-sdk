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
using Xarchive0.Requests.Hip3Liquidations;

namespace Xarchive0.Api;

public sealed class Hip3Liquidations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3Liquidations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 liquidation levels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLiquidationLevels"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3LiquidationLevelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Projected forced-liquidation levels computed from clearinghouse positions and margin state, aggregated into price buckets around the snapshot mark price. Snapshots are computed roughly every 5 minutes; the response's snapshot_ts identifies the snapshot served. Historical snapshots are retained from 2026-07-27: use the at parameter for a point-in-time read, or the /history variant to enumerate snapshots with cursor pagination. Available on every plan; the endpoint carries a premium per-request credit cost. Note: before 2026-07-27 this path served a pending trigger-order map; that data now lives at /orders/{symbol}/trigger-levels. For HIP-3, cross-margined exposure is reported in flagged_notional and excluded from buckets.
    /// </remarks>
    public Task<ApiResponseLiquidationLevels> GetHip3LiquidationLevels(GetHip3LiquidationLevelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/liquidations/{symbol}/levels"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("range_pct", request.RangePct),
                new Param("buckets", request.Buckets),
                new Param("side", request.Side),
                new Param("at", request.At),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLiquidationLevels>(),
            GetHip3LiquidationLevelsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 liquidation levels history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLiquidationLevelsHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3LiquidationLevelsHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Historical liquidation-levels snapshots (about every 5 minutes, retained from 2026-07-27), ascending by <c>snapshot_ts</c>. Cursor pagination: pass <c>start</c>/<c>end</c>/<c>limit</c> and follow <c>meta.next_cursor</c> as the <c>cursor</c> parameter. <c>summary=true</c> omits only <c>levels</c> while retaining <c>snapshot_ts</c>, <c>block_number</c>, <c>mid_price</c>, <c>total_long</c>, <c>total_short</c>, and <c>flagged_notional</c>.
    /// </remarks>
    public Task<ApiResponseLiquidationLevelsHistory> GetHip3LiquidationLevelsHistory(GetHip3LiquidationLevelsHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/liquidations/{symbol}/levels/history"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("summary", request.Summary),
                new Param("range_pct", request.RangePct),
                new Param("buckets", request.Buckets),
                new Param("side", request.Side),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLiquidationLevelsHistory>(),
            GetHip3LiquidationLevelsHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
