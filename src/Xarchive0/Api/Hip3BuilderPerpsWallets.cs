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
using Xarchive0.Requests.Hip3BuilderPerpsWallets;

namespace Xarchive0.Api;

public sealed class Hip3BuilderPerpsWallets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsWallets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Classify HIP-3 wallets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseWalletClassifyData"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ClassifyHip3WalletsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return precomputed daily behavioral metrics for active HIP-3 wallets with filtering, sorting, and pagination. Explicit endpoint cost is 10 credits per request, with row-based metering applied to returned wallet count where enabled.
    /// </remarks>
    public Task<ApiResponseWalletClassifyData> ClassifyHip3Wallets(ClassifyHip3WalletsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/wallets/classify"),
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
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseWalletClassifyData>(),
            ClassifyHip3WalletsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
