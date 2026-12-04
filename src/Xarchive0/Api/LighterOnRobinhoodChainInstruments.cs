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
using Xarchive0.Requests.LighterOnRobinhoodChainInstruments;

namespace Xarchive0.Api;

/// <summary>
/// Lighter on Robinhood Chain is the second Lighter deployment: 84 USDG-quoted markets, 57 perpetuals and 27 spot. Perpetual symbols are uppercase (BTC); spot pairs are dashed (AAPL-USDG). Symbols can match Lighter mainnet symbols but name different markets.
/// </summary>
public sealed class LighterOnRobinhoodChainInstruments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterOnRobinhoodChainInstruments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Lighter on Robinhood Chain instrument
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterInstrument0XArchiveLighterOnRobinhoodChainInstrumentsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRhLighterInstrumentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the specification of one Lighter on Robinhood Chain market. Returns a <c>LighterInstrument</c> object with fees, market ID, and minimum order amounts.
    /// </remarks>
    public Task<ApiResponseLighterInstrument0XArchiveLighterOnRobinhoodChainInstrumentsApi> GetRhLighterInstrument(GetRhLighterInstrumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/instruments/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterInstrument0XArchiveLighterOnRobinhoodChainInstrumentsApi>(),
            GetRhLighterInstrumentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Lighter on Robinhood Chain instruments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterInstrumentArray0XArchiveLighterOnRobinhoodChainInstrumentsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRhLighterInstrumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List every Lighter on Robinhood Chain market with its specification: 84 USDG-quoted markets, 57 perpetuals (<c>market_type: perp</c>, uppercase symbols such as BTC) and 27 spot pairs (<c>market_type: spot</c>, dashed symbols such as AAPL-USDG). Returns <c>LighterInstrument</c> objects with fees, market IDs, and minimum order amounts. Symbols can match Lighter mainnet symbols but name different markets.
    /// </remarks>
    public Task<ApiResponseLighterInstrumentArray0XArchiveLighterOnRobinhoodChainInstrumentsApi> ListRhLighterInstruments(ListRhLighterInstrumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/rh-lighter/instruments"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterInstrumentArray0XArchiveLighterOnRobinhoodChainInstrumentsApi>(),
            ListRhLighterInstrumentsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
