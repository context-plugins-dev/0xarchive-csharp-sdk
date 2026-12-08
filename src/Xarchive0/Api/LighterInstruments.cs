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
using Xarchive0.Requests.LighterInstruments;

namespace Xarchive0.Api;

/// <summary>
/// Lighter available trading instruments and their specifications.
/// </summary>
public sealed class LighterInstruments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterInstruments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Lighter instrument
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterInstrument"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterInstrumentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get details for a specific Lighter trading instrument. Returns a <c>LighterInstrument</c> object which includes fees, market ID, and minimum order amounts.
    /// </remarks>
    public Task<ApiResponseLighterInstrument> GetLighterInstrument(GetLighterInstrumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/instruments/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterInstrument>(),
            GetLighterInstrumentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Lighter instruments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterInstrumentArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLighterInstrumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get all available Lighter trading instruments with their specifications. Returns <c>LighterInstrument</c> objects which include fees, market IDs, and minimum order amounts.
    /// </remarks>
    public Task<ApiResponseLighterInstrumentArray> ListLighterInstruments(ListLighterInstrumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/instruments"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterInstrumentArray>(),
            ListLighterInstrumentsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
