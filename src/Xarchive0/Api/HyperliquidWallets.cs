using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xarchive0.Core;
using Xarchive0.Core.Exceptions;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;
using Xarchive0.Core.Request;
using Xarchive0.Core.Response;
using Xarchive0.Errors;
using Xarchive0.Models;
using Xarchive0.Requests.HyperliquidWallets;

namespace Xarchive0.Api;

/// <summary>
/// Wallet behavioral metrics for Hyperliquid perpetuals: per-wallet profiles and filtered wallet lists.
/// </summary>
public sealed class HyperliquidWallets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HyperliquidWallets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Classify Hyperliquid wallets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWalletClassifyData"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ClassifyHyperliquidWalletsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return precomputed daily behavioral metrics for active Hyperliquid wallets with filtering, sorting, and pagination. Explicit endpoint cost is 10 credits per request, with row-based metering applied to returned wallet count where enabled.
    /// </remarks>
    public Task<ApiResponseWalletClassifyData> ClassifyHyperliquidWallets(ClassifyHyperliquidWalletsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/wallets/classify"),
            [],
            [
                new Param("min_orders", request.MinOrders),
                new Param("min_volume_usd", request.MinVolumeUsd),
                new Param("sort", request.Sort),
                new Param("order", request.Order),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("uses_twap", request.UsesTwap),
                new Param("uses_priority_gas", request.UsesPriorityGas),
                new Param("min_cancel_rate", request.MinCancelRate),
                new Param("max_cancel_rate", request.MaxCancelRate),
                new Param("date", request.Date?.ToDate()),
            ],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWalletClassifyData>(),
            ClassifyHyperliquidWalletsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Hyperliquid wallet profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWalletProfile"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHyperliquidWalletProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Behavioral metrics for one wallet on Hyperliquid perpetuals over the last <c>hours</c>: order mix (cancel, fill, IOC, post-only, TP/SL, and trigger ratios), order sizes, cancel speed, fill volume and maker share, fees, realized PnL, liquidations, and TWAP, client order ID, priority gas, and builder usage. Without <c>coin</c>, metrics come from daily aggregates: every UTC day that overlaps the window counts in full, and <c>unique_coins_traded</c> and <c>unique_fill_coins</c> are the largest single-day counts. With <c>coin</c>, the window is exact.
    /// </remarks>
    public Task<ApiResponseWalletProfile> GetHyperliquidWalletProfile(GetHyperliquidWalletProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/wallets/{address}/profile"),
            [new TemplateParam("address", request.Address)],
            [new Param("coin", request.Coin), new Param("hours", request.Hours)],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWalletProfile>(),
            GetHyperliquidWalletProfileError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
