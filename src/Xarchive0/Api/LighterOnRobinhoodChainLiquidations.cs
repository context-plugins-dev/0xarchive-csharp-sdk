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
using Xarchive0.Requests.LighterOnRobinhoodChainLiquidations;

namespace Xarchive0.Api;

/// <summary>
/// Lighter on Robinhood Chain liquidation events and aggregated liquidation volume from June 26, 2026 20:10:26 UTC. Rows from before live capture began on August 22, 2026 carry <c>source: "bucket"</c> and an empty <c>raw_json</c>, and live-captured rows carry <c>source: "ws"</c> and the venue's raw JSON. The earlier rows were backfilled from the venue's finalized export.
/// </summary>
public sealed class LighterOnRobinhoodChainLiquidations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterOnRobinhoodChainLiquidations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Lighter on Robinhood Chain liquidation volume
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterLiquidationVolumeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterLiquidationVolumeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get aggregated Lighter on Robinhood Chain liquidation volume in time-bucketed intervals, from June 26, 2026 20:10:26 UTC. Volume before live capture began on August 22, 2026 comes from rows backfilled from the venue's finalized export. Long/short classification follows Lighter liquidation trade semantics. Explicit endpoint cost is 3 credits per request.
    /// </remarks>
    public Task<ApiResponseLighterLiquidationVolumeArray> GetRhLighterLiquidationVolume(GetRhLighterLiquidationVolumeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/liquidations/{symbol}/volume"),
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
            JsonResponse.Create<ApiResponseLighterLiquidationVolumeArray>(),
            GetRhLighterLiquidationVolumeError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter on Robinhood Chain liquidation events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterLiquidationArray0XArchiveLighterOnRobinhoodChainLiquidationsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterLiquidationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Lighter on Robinhood Chain liquidation events in a bounded time range using cursor pagination. Served from June 26, 2026 20:10:26 UTC. Rows from before live capture began on August 22, 2026 carry <c>source: "bucket"</c> and an empty <c>raw_json</c>, and live-captured rows carry <c>source: "ws"</c> and the venue's raw JSON. The earlier rows were backfilled from the venue's finalized export. Explicit endpoint cost is 3 credits per request.
    /// </remarks>
    public Task<ApiResponseLighterLiquidationArray0XArchiveLighterOnRobinhoodChainLiquidationsApi> GetRhLighterLiquidations(GetRhLighterLiquidationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/liquidations/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterLiquidationArray0XArchiveLighterOnRobinhoodChainLiquidationsApi>(),
            GetRhLighterLiquidationsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
