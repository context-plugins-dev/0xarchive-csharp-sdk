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
using Xarchive0.Requests.Hip3Orders;

namespace Xarchive0.Api;

public sealed class Hip3Orders
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3Orders(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 trigger levels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTriggerLevels"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3TriggerLevelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Currently pending stop-loss and take-profit trigger orders grouped into price buckets near the current mid/mark price. These are voluntary trigger orders, not projected forced liquidations; for forced-liquidation levels use /liquidations/{symbol}/levels. Current-state map: <c>as_of</c> is the block time of the newest trigger-order event it reflects and <c>as_of_block</c> the last block it reflects, both <c>null</c> when unknown. Historical snapshots (15-minute cadence, retained from 2026-07-27) are at the /history variant.
    /// </remarks>
    public Task<ApiResponseTriggerLevels> GetHip3TriggerLevels(GetHip3TriggerLevelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orders/{symbol}/trigger-levels"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("range_pct", request.RangePct),
                new Param("buckets", request.Buckets),
                new Param("side", request.Side),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseTriggerLevels>(),
            GetHip3TriggerLevelsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 trigger levels history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTriggerLevelsHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3TriggerLevelsHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Historical trigger-levels snapshots (15-minute cadence, retained from 2026-07-27), ascending by snapshot_ts. Cursor pagination: pass start/end/limit and follow meta.next_cursor as the cursor parameter. summary=true lists snapshots cheaply without histograms.
    /// </remarks>
    public Task<ApiResponseTriggerLevelsHistory> GetHip3TriggerLevelsHistory(GetHip3TriggerLevelsHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/orders/{symbol}/trigger-levels/history"),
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
            JsonResponse.Create<ApiResponseTriggerLevelsHistory>(),
            GetHip3TriggerLevelsHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
