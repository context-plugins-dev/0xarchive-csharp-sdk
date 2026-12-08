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
using Xarchive0.Requests.HyperliquidOpenInterest;

namespace Xarchive0.Api;

/// <summary>
/// Hyperliquid historical open interest and market context data. Data from May 2023.
/// </summary>
public sealed class HyperliquidOpenInterest
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HyperliquidOpenInterest(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get current Hyperliquid open interest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOpenInterest"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrentHyperliquidOpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest open interest value and market context.
    /// </remarks>
    public Task<ApiResponseOpenInterest> GetCurrentHyperliquidOpenInterest(GetCurrentHyperliquidOpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/openinterest/{symbol}/current"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOpenInterest>(),
            GetCurrentHyperliquidOpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid open interest history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOpenInterestArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidOpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get historical open interest data with associated market context (mark price, oracle price, volume, etc.). Data available from May 2023.
    /// </remarks>
    public Task<ApiResponseOpenInterestArray> GetHyperliquidOpenInterest(GetHyperliquidOpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/openinterest/{symbol}"),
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
            JsonResponse.Create<ApiResponseOpenInterestArray>(),
            GetHyperliquidOpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
