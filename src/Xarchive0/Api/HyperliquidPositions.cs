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
using Xarchive0.Requests.HyperliquidPositions;

namespace Xarchive0.Api;

/// <summary>
/// Hyperliquid core perpetual positions by wallet address: current and as-of positions, account summaries, hourly history, the position change log, the funding each position paid or received, and market-wide listings. Change log from May 25, 2025 15:00 UTC; hourly history from June 7, 2026 18:00 UTC; funding payments from September 27, 2025 10:00 UTC; live snapshots every 5 minutes.
/// </summary>
public sealed class HyperliquidPositions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HyperliquidPositions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get all Hyperliquid positions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMarketPositionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidAllPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every open position across all markets at one committed hourly snapshot (default: the latest), for bulk loading. Each row carries <c>snapshot_ts</c>. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseMarketPositionArray> GetHyperliquidAllPositions(GetHyperliquidAllPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/positions"),
            [],
            [
                new Param("hour", request.Hour),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("format", request.Format),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseMarketPositionArray>(),
            GetHyperliquidAllPositionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid market positions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMarketPositionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidMarketPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every open position in one market at the latest live snapshot, or at the committed hourly snapshot <c>hour</c>, sorted by position value, largest first. The first page carries <c>meta.totals</c> over the whole filtered set. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseMarketPositionArray> GetHyperliquidMarketPositions(GetHyperliquidMarketPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/positions/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("hour", request.Hour),
                new Param("side", request.Side),
                new Param("min_value", request.MinValue),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseMarketPositionArray>(),
            GetHyperliquidMarketPositionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid market positions summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMarketPositionsSummaryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidMarketPositionsSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Long and short counts, sizes, values, average entries, and top-10 concentration for one market. Without <c>start</c> and <c>end</c>, one point at the latest live snapshot; with them, one point per committed hour in <c>[start, end)</c>, at most 168 hours per page. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseMarketPositionsSummaryArray> GetHyperliquidMarketPositionsSummary(GetHyperliquidMarketPositionsSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/positions/{symbol}/summary"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseMarketPositionsSummaryArray>(),
            GetHyperliquidMarketPositionsSummaryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid wallet account summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseAccountSummaryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidWalletAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Clearinghouse account summary of one wallet at the latest live snapshot: account value, margin used, and position totals. Billed at 1 credit per request.
    /// </remarks>
    public Task<ApiResponseAccountSummaryArray> GetHyperliquidWalletAccount(GetHyperliquidWalletAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/wallets/{address}/account"),
            [new TemplateParam("address", request.Address)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseAccountSummaryArray>(),
            GetHyperliquidWalletAccountError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid wallet account history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseAccountSummaryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidWalletAccountHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Hourly account summaries of one wallet in <c>[start, end)</c>, each with <c>snapshot_ts</c>. Takes no <c>symbol</c> filter. Hourly history starts June 7, 2026 18:00 UTC. Billed at 1 credit per request.
    /// </remarks>
    public Task<ApiResponseAccountSummaryArray> GetHyperliquidWalletAccountHistory(GetHyperliquidWalletAccountHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/wallets/{address}/account/history"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseAccountSummaryArray>(),
            GetHyperliquidWalletAccountHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid wallet funding payments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingPaymentArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidWalletFundingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Funding one wallet paid or received in <c>[start, end)</c>: one row per position per hourly settlement, ordered by timestamp, then symbol. <c>funding_amount</c> is the wallet's cash flow in the market's collateral: positive when received, negative when paid. One request covers at most 31 days; page through longer histories one window at a time. Funding payments start September 27, 2025 10:00 UTC; an empty window before that carries <c>meta.coverage_from</c> and <c>meta.notice</c>. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseFundingPaymentArray> GetHyperliquidWalletFunding(GetHyperliquidWalletFundingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/wallets/{address}/funding"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("symbol", request.Symbol),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseFundingPaymentArray>(),
            GetHyperliquidWalletFundingError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid wallet position changes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePositionChangeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidWalletPositionChangesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Position change log of one wallet in <c>[start, end)</c>: every trade, liquidation, deleverage, or settlement leg with the position before and after, in timestamp order. <c>end</c> is clamped to <c>meta.built_through</c>. A window too large to answer in time returns an error asking for a narrower one. The change log starts May 25, 2025 15:00 UTC, so as-of reads reach back to then; hourly history starts June 7, 2026 18:00 UTC; live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponsePositionChangeArray> GetHyperliquidWalletPositionChanges(GetHyperliquidWalletPositionChangesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/wallets/{address}/positions/changes"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("symbol", request.Symbol),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponsePositionChangeArray>(),
            GetHyperliquidWalletPositionChangesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid wallet positions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWalletPositions"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidWalletPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Open positions of one wallet: the latest live snapshot, or the state at <c>timestamp</c>. Hyperliquid core also returns the account summary on the first page of a snapshot read. An empty result reports <c>account_seen</c>. The change log starts May 25, 2025 15:00 UTC, so as-of reads reach back to then; hourly history starts June 7, 2026 18:00 UTC; live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseWalletPositions> GetHyperliquidWalletPositions(GetHyperliquidWalletPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/wallets/{address}/positions"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("timestamp", request.Timestamp),
                new Param("symbol", request.Symbol),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWalletPositions>(),
            GetHyperliquidWalletPositionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid wallet position history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePositionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidWalletPositionsHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Hourly position rows of one wallet in <c>[start, end)</c>, one row per open position per committed hour, each with <c>snapshot_ts</c>. The change log starts May 25, 2025 15:00 UTC, so as-of reads reach back to then; hourly history starts June 7, 2026 18:00 UTC; live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponsePositionArray> GetHyperliquidWalletPositionsHistory(GetHyperliquidWalletPositionsHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/wallets/{address}/positions/history"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("symbol", request.Symbol),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponsePositionArray>(),
            GetHyperliquidWalletPositionsHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
