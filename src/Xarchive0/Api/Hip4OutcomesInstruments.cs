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
using Xarchive0.Requests.Hip4OutcomesInstruments;

namespace Xarchive0.Api;

/// <summary>
/// HIP-4 per-side instrument discovery (one row per <c>#N</c> coin). Each outcome has two sides: side 0 (Yes) and side 1 (No). Coins are <c>#</c>-prefixed. Data from May 2026.
/// </summary>
public sealed class Hip4OutcomesInstruments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip4OutcomesInstruments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-4 instrument
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip4Outcome"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip4InstrumentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a single HIP-4 per-side instrument by coin id (e.g., <c>0</c>, <c>1</c>). The <c>#</c>-prefixed form (<c>#0</c>, <c>#1</c>) is also accepted.
    /// </remarks>
    public Task<ApiResponseHip4Outcome> GetHip4Instrument(GetHip4InstrumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/instruments/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip4Outcome>(),
            GetHip4InstrumentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List HIP-4 instruments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip4OutcomeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHip4InstrumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all HIP-4 outcome-market per-side instruments (one row per <c>#N</c> coin). Each outcome has two sides: side 0 (Yes) and side 1 (No). Coins are <c>#</c>-prefixed.
    /// </remarks>
    public Task<ApiResponseHip4OutcomeArray> ListHip4Instruments(ListHip4InstrumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip4/instruments"),
            [],
            [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip4OutcomeArray>(),
            ListHip4InstrumentsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
