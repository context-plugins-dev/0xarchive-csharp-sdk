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
using Xarchive0.Requests.Hip3BuilderPerpsPositions;

namespace Xarchive0.Api;

/// <summary>
/// HIP-3 builder perpetual positions by wallet address, optionally scoped to one dex: current and as-of positions, account summaries per dex, hourly history, the position change log, the funding each position paid or received, and market-wide listings. Change log from October 13, 2025; hourly history from June 7, 2026 18:00 UTC (later for some dexes); funding payments from October 13, 2025 13:00 UTC; live snapshots every 5 minutes.
/// </summary>
public sealed class Hip3BuilderPerpsPositions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsPositions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get all HIP-3 positions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMarketPositionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3AllPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every open position across all markets at one committed hourly snapshot (default: the latest), for bulk loading. Each row carries <c>snapshot_ts</c>. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseMarketPositionArray> GetHip3AllPositions(GetHip3AllPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/positions"),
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
            GetHip3AllPositionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 market positions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMarketPositionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3MarketPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every open position in one market at the latest live snapshot, or at the committed hourly snapshot <c>hour</c>, sorted by position value, largest first. The first page carries <c>meta.totals</c> over the whole filtered set. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseMarketPositionArray> GetHip3MarketPositions(GetHip3MarketPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/positions/{symbol}"),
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
            GetHip3MarketPositionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 market positions summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMarketPositionsSummaryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3MarketPositionsSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Long and short counts, sizes, values, average entries, and top-10 concentration for one market. Without <c>start</c> and <c>end</c>, one point at the latest live snapshot; with them, one point per committed hour in <c>[start, end)</c>, at most 168 hours per page. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseMarketPositionsSummaryArray> GetHip3MarketPositionsSummary(GetHip3MarketPositionsSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/positions/{symbol}/summary"),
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
            GetHip3MarketPositionsSummaryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 wallet account summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseAccountSummaryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3WalletAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Clearinghouse account summary of one wallet at the latest live snapshot: account value, margin used, and position totals. HIP-3 keeps one account per dex: the response has one row per dex, or one row with <c>dex</c>. Billed at 1 credit per request.
    /// </remarks>
    public Task<ApiResponseAccountSummaryArray> GetHip3WalletAccount(GetHip3WalletAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/wallets/{address}/account"),
            [new TemplateParam("address", request.Address)],
            [new Param("dex", request.Dex)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseAccountSummaryArray>(),
            GetHip3WalletAccountError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 wallet account history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseAccountSummaryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3WalletAccountHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Hourly account summaries of one wallet in <c>[start, end)</c>, each with <c>snapshot_ts</c>. Takes no <c>symbol</c> filter. Hourly history starts June 7, 2026 18:00 UTC. Billed at 1 credit per request.
    /// </remarks>
    public Task<ApiResponseAccountSummaryArray> GetHip3WalletAccountHistory(GetHip3WalletAccountHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/wallets/{address}/account/history"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("dex", request.Dex),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseAccountSummaryArray>(),
            GetHip3WalletAccountHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 wallet funding payments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseFundingPaymentArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3WalletFundingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Funding one wallet paid or received in <c>[start, end)</c> on HIP-3 dex markets: one row per position per hourly settlement, ordered by timestamp, then symbol. <c>funding_amount</c> is the wallet's cash flow in the market's collateral: positive when received, negative when paid. One request covers at most 31 days; page through longer histories one window at a time. Funding payments start October 13, 2025 13:00 UTC; an empty window before that carries <c>meta.coverage_from</c> and <c>meta.notice</c>. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseFundingPaymentArray> GetHip3WalletFunding(GetHip3WalletFundingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/wallets/{address}/funding"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("symbol", request.Symbol),
                new Param("dex", request.Dex),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseFundingPaymentArray>(),
            GetHip3WalletFundingError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 wallet position changes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePositionChangeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3WalletPositionChangesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Position change log of one wallet in <c>[start, end)</c>: every trade, liquidation, deleverage, or settlement leg with the position before and after, in timestamp order. <c>end</c> is clamped to <c>meta.built_through</c>. A window too large to answer in time returns an error asking for a narrower one. The change log starts October 13, 2025; hourly history starts June 7, 2026 18:00 UTC (later for some dexes); live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponsePositionChangeArray> GetHip3WalletPositionChanges(GetHip3WalletPositionChangesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/wallets/{address}/positions/changes"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("symbol", request.Symbol),
                new Param("dex", request.Dex),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponsePositionChangeArray>(),
            GetHip3WalletPositionChangesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 wallet positions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWalletPositions"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3WalletPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Open positions of one wallet: the latest live snapshot, or the state at <c>timestamp</c>. Scope to one dex with <c>dex</c> to also get that dex's account summary. An empty result reports <c>account_seen</c>. The change log starts October 13, 2025; hourly history starts June 7, 2026 18:00 UTC (later for some dexes); live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseWalletPositions> GetHip3WalletPositions(GetHip3WalletPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/wallets/{address}/positions"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("timestamp", request.Timestamp),
                new Param("symbol", request.Symbol),
                new Param("dex", request.Dex),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWalletPositions>(),
            GetHip3WalletPositionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 wallet position history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePositionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3WalletPositionsHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Hourly position rows of one wallet in <c>[start, end)</c>, one row per open position per committed hour, each with <c>snapshot_ts</c>. The change log starts October 13, 2025; hourly history starts June 7, 2026 18:00 UTC (later for some dexes); live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponsePositionArray> GetHip3WalletPositionsHistory(GetHip3WalletPositionsHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/wallets/{address}/positions/history"),
            [new TemplateParam("address", request.Address)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("symbol", request.Symbol),
                new Param("dex", request.Dex),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponsePositionArray>(),
            GetHip3WalletPositionsHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
