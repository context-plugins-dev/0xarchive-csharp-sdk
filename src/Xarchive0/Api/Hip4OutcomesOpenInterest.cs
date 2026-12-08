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
using Xarchive0.Requests.Hip4OutcomesOpenInterest;

namespace Xarchive0.Api;

/// <summary>
/// HIP-4 outcome markets per-side open interest history. Display/paired/parity aggregates live on the <c>/outcomes/{outcome_id}</c> detail endpoint, not here. Data from May 2026.
/// </summary>
public sealed class Hip4OutcomesOpenInterest
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip4OutcomesOpenInterest(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get current HIP-4 open interest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip4OpenInterest"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrentHip4OpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest per-side open interest value for a HIP-4 outcome side. Mirrors HIP-3 OI shape plus <c>outcome_id</c> and <c>side</c> fields. Note: <c>mark_price</c> for HIP-4 outcomes is an implied probability in [0,1], not a USD price; same field name as perps because Hyperliquid upstream uses <c>markPx</c> for both.
    /// </remarks>
    public Task<ApiResponseHip4OpenInterest> GetCurrentHip4OpenInterest(GetCurrentHip4OpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/openinterest/{symbol}/current"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip4OpenInterest>(),
            GetCurrentHip4OpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-4 open interest history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip4OpenInterestArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4OpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical per-side open interest data for a HIP-4 outcome side. Mirrors HIP-3 OI shape plus <c>outcome_id</c> and <c>side</c> fields. Display/paired/parity aggregates (sum across both sides, paired-set supply, side-supply parity check) live on <c>/outcomes/{outcome_id}.aggregated_oi</c>, NOT on this endpoint. Note: <c>mark_price</c> for HIP-4 outcomes is an implied probability in [0,1], not a USD price; same field name as perps because Hyperliquid upstream uses <c>markPx</c> for both. Data available from May 2026.
    /// </remarks>
    public Task<ApiResponseHip4OpenInterestArray> GetHip4OpenInterest(GetHip4OpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/openinterest/{symbol}"),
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
            JsonResponse.Create<ApiResponseHip4OpenInterestArray>(),
            GetHip4OpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
