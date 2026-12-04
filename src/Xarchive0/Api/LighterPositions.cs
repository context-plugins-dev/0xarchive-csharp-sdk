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
using Xarchive0.Requests.LighterPositions;

namespace Xarchive0.Api;

/// <summary>
/// Lighter mainnet account positions by account index: current and as-of positions, hourly history, the position change log, market-wide listings, and an L1 address resolver. Change log and hourly history from January 17, 2025; live snapshots every 2 minutes.
/// </summary>
public sealed class LighterPositions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LighterPositions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Lighter account position changes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePositionChangeArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterAccountPositionChangesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Position change log of one account in <c>[start, end)</c>: every trade, liquidation, deleverage, or settlement leg with the position before and after, in timestamp order. <c>end</c> is clamped to <c>meta.built_through</c>. A window too large to answer in time returns an error asking for a narrower one. The change log and hourly history start January 17, 2025; live snapshots refresh every 2 minutes. Rows past the trade finalization watermark are preliminary (<c>finalized: false</c>). Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponsePositionChangeArray> GetLighterAccountPositionChanges(GetLighterAccountPositionChangesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/accounts/{account_index}/positions/changes"),
            [new TemplateParam("account_index", request.AccountIndex)],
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
            GetLighterAccountPositionChangesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter account positions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWalletPositions"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterAccountPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Open positions of one account: the latest live snapshot, or the state at <c>timestamp</c>. The first page of a snapshot read without <c>symbol</c> also returns the account's position aggregates. An empty result reports <c>account_seen</c>. The change log and hourly history start January 17, 2025; live snapshots refresh every 2 minutes. Rows past the trade finalization watermark are preliminary (<c>finalized: false</c>). Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseWalletPositions> GetLighterAccountPositions(GetLighterAccountPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/accounts/{account_index}/positions"),
            [new TemplateParam("account_index", request.AccountIndex)],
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
            GetLighterAccountPositionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter account position history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponsePositionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterAccountPositionsHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Hourly position rows of one account in <c>[start, end)</c>, one row per open position per committed hour, each with <c>snapshot_ts</c>. The change log and hourly history start January 17, 2025; live snapshots refresh every 2 minutes. Rows past the trade finalization watermark are preliminary (<c>finalized: false</c>). Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponsePositionArray> GetLighterAccountPositionsHistory(GetLighterAccountPositionsHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/accounts/{account_index}/positions/history"),
            [new TemplateParam("account_index", request.AccountIndex)],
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
            GetLighterAccountPositionsHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter account summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseAccountSummaryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterAccountSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Position aggregates of one account at the latest live snapshot: totals, long and short value, and the number of open positions. Lighter returns position aggregates only, not balances. Billed at 1 credit per request.
    /// </remarks>
    public Task<ApiResponseAccountSummaryArray> GetLighterAccountSummary(GetLighterAccountSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/accounts/{account_index}/account"),
            [new TemplateParam("account_index", request.AccountIndex)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseAccountSummaryArray>(),
            GetLighterAccountSummaryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter account summary history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseAccountSummaryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterAccountSummaryHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Hourly position aggregates of one account in <c>[start, end)</c>, one point per committed hour (hours with no open position read as zeros). Takes no <c>symbol</c> or <c>dex</c> filter. Billed at 1 credit per request.
    /// </remarks>
    public Task<ApiResponseAccountSummaryArray> GetLighterAccountSummaryHistory(GetLighterAccountSummaryHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/accounts/{account_index}/account/history"),
            [new TemplateParam("account_index", request.AccountIndex)],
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
            GetLighterAccountSummaryHistoryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resolve Lighter accounts by L1 address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseLighterL1Accounts"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterAccountsByL1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the Lighter mainnet account indices owned by an L1 address, with <c>total_accounts</c>. Lighter position routes take account indices. Not available on Lighter on Robinhood Chain. Billed at 1 credit per request.
    /// </remarks>
    public Task<ApiResponseLighterL1Accounts> GetLighterAccountsByL1(GetLighterAccountsByL1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/accounts"),
            [],
            [
                new Param("l1_address", request.L1Address),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseLighterL1Accounts>(),
            GetLighterAccountsByL1Error.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all Lighter positions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMarketPositionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterAllPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every open position across all markets at one committed hourly snapshot (default: the latest), for bulk loading. Each row carries <c>snapshot_ts</c>. System accounts are excluded unless <c>include_system=true</c>. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseMarketPositionArray> GetLighterAllPositions(GetLighterAllPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/positions"),
            [],
            [
                new Param("hour", request.Hour),
                new Param("include_system", request.IncludeSystem),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("format", request.Format),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseMarketPositionArray>(),
            GetLighterAllPositionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter market positions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMarketPositionArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterMarketPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every open position in one market at the latest live snapshot, or at the committed hourly snapshot <c>hour</c>, sorted by position value, largest first. The first page carries <c>meta.totals</c> over the whole filtered set. System accounts are excluded unless <c>include_system=true</c>. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseMarketPositionArray> GetLighterMarketPositions(GetLighterMarketPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/positions/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("hour", request.Hour),
                new Param("side", request.Side),
                new Param("min_value", request.MinValue),
                new Param("include_system", request.IncludeSystem),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseMarketPositionArray>(),
            GetLighterMarketPositionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lighter market positions summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseMarketPositionsSummaryArray"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLighterMarketPositionsSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Long and short counts, sizes, values, average entries, and top-10 concentration for one market. Without <c>start</c> and <c>end</c>, one point at the latest live snapshot; with them, one point per committed hour in <c>[start, end)</c>, at most 168 hours per page. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.
    /// </remarks>
    public Task<ApiResponseMarketPositionsSummaryArray> GetLighterMarketPositionsSummary(GetLighterMarketPositionsSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/lighter/positions/{symbol}/summary"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("include_system", request.IncludeSystem),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseMarketPositionsSummaryArray>(),
            GetLighterMarketPositionsSummaryError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
