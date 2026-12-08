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
using Xarchive0.Requests.Legacy;

namespace Xarchive0.Api;

/// <summary>
/// Deprecated endpoints that default to Hyperliquid. Use the exchange-specific endpoints (<c>/v1/hyperliquid/*</c>, <c>/v1/lighter/*</c>, <c>/v1/hyperliquid/hip3/*</c>) instead.
/// </summary>
public sealed class Legacy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Legacy(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get current funding rate (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingRate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrentFundingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/funding/{symbol}/current</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get the latest funding rate for a coin.
    /// </para>
    /// </remarks>
    public Task<ApiResponseFundingRate> GetCurrentFunding(GetCurrentFundingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/funding/{symbol}/current"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseFundingRate>(),
            GetCurrentFundingError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get current open interest (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOpenInterest"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrentOpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/openinterest/{symbol}/current</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get the latest open interest value and market context.
    /// </para>
    /// </remarks>
    public Task<ApiResponseOpenInterest> GetCurrentOpenInterest(GetCurrentOpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/openinterest/{symbol}/current"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOpenInterest>(),
            GetCurrentOpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get funding rate history (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingRateArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFundingHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/funding/{symbol}</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get historical funding rates. Hyperliquid settles funding every hour.
    /// </para>
    /// </remarks>
    public Task<ApiResponseFundingRateArray> GetFundingHistory(GetFundingHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/funding/{symbol}"),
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
            JsonResponse.Create<ApiResponseFundingRateArray>(),
            GetFundingHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get instrument (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseInstrument"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInstrumentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/instruments/{symbol}</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get details for a specific trading instrument.
    /// </para>
    /// </remarks>
    public Task<ApiResponseInstrument> GetInstrument(GetInstrumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/instruments/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseInstrument>(),
            GetInstrumentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get open interest history (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOpenInterestArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOpenInterestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/openinterest/{symbol}</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get historical open interest data with associated market context (mark price, oracle price, volume, etc.).
    /// </para>
    /// </remarks>
    public Task<ApiResponseOpenInterestArray> GetOpenInterest(GetOpenInterestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/openinterest/{symbol}"),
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
            JsonResponse.Create<ApiResponseOpenInterestArray>(),
            GetOpenInterestError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get order book (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOrderBook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOrderbookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/orderbook/{symbol}</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get the latest deprecated compatibility order book snapshot for a coin, or at a specific timestamp. This Hyperliquid compatibility route is capped at the native 20 price levels per side.
    /// </para>
    /// </remarks>
    public Task<ApiResponseOrderBook> GetOrderbook(GetOrderbookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/orderbook/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("timestamp", request.Timestamp), new Param("depth", request.Depth)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOrderBook>(),
            GetOrderbookError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get order book history (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseOrderBookArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOrderbookHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/orderbook/{symbol}/history</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get historical deprecated compatibility order book snapshots within a time range. Historical windows use <c>start</c> and <c>end</c> Unix-millisecond query parameters. This Hyperliquid compatibility route is capped at 20 levels per side.
    /// </para>
    /// </remarks>
    public Task<ApiResponseOrderBookArray> GetOrderbookHistory(GetOrderbookHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/orderbook/{symbol}/history"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("depth", request.Depth),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseOrderBookArray>(),
            GetOrderbookHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get trades (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTradeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/trades/{symbol}</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get historical trades (fills) for a coin within a time range. Includes full execution details like fees, PnL, and position direction.
    /// </para>
    /// <para>
    /// <b>Pagination:</b> Use the <c>cursor</c> parameter with the timestamp from the previous response's <c>next_cursor</c> for efficient pagination through large datasets.
    /// </para>
    /// </remarks>
    public Task<ApiResponseTradeArray> GetTrades(GetTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/trades/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("side", request.Side),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseTradeArray>(),
            GetTradesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get trades with cursor pagination (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseTradeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTradesCursorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/trades/{symbol}</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get historical trades using cursor-based pagination. This is the same as <c>/v1/trades/{symbol}</c> with cursor pagination (which is now the default). This endpoint is maintained for backwards compatibility and explicit cursor-only usage.
    /// </para>
    /// </remarks>
    public Task<ApiResponseTradeArray> GetTradesCursor(GetTradesCursorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/trades/{symbol}/cursor"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("side", request.Side),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseTradeArray>(),
            GetTradesCursorError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List instruments (Deprecated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseInstrumentArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInstrumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Deprecated:</b> use <c>/v1/hyperliquid/instruments</c>, which serves the same Hyperliquid data. Responses carry <c>Deprecation: true</c> and <c>Link: ; rel="successor-version"</c>. No removal date is set.
    /// <para>
    /// Get all available trading instruments with their specifications.
    /// </para>
    /// </remarks>
    public Task<ApiResponseInstrumentArray> ListInstruments(ListInstrumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/instruments"),
            [],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseInstrumentArray>(),
            ListInstrumentsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
