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
using Xarchive0.Requests.HyperliquidInstruments;

namespace Xarchive0.Api;

/// <summary>
/// Hyperliquid available trading instruments and their specifications. Authenticated inventory contains 232 core perpetual rows.
/// </summary>
public sealed class HyperliquidInstruments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HyperliquidInstruments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Hyperliquid instrument
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseInstrument"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidInstrumentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get details for a specific Hyperliquid trading instrument.
    /// </remarks>
    public Task<ApiResponseInstrument> GetHyperliquidInstrument(GetHyperliquidInstrumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/instruments/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseInstrument>(),
            GetHyperliquidInstrumentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Hyperliquid instruments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseInstrumentArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHyperliquidInstrumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get all available Hyperliquid trading instruments with their specifications.
    /// </remarks>
    public Task<ApiResponseInstrumentArray> ListHyperliquidInstruments(ListHyperliquidInstrumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/instruments"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseInstrumentArray>(),
            ListHyperliquidInstrumentsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
