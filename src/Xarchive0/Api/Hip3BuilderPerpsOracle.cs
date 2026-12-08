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
using Xarchive0.Requests.Hip3BuilderPerpsOracle;

namespace Xarchive0.Api;

public sealed class Hip3BuilderPerpsOracle
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Hip3BuilderPerpsOracle(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get HIP-3 oracle discovery bounds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip3OracleDiscoveryBounds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3OracleDiscoveryBoundsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the instantaneous discovery bounds for a HIP-3 market using the current reference price and max leverage. The full ratcheted range can be wider when deployer-specific reset config applies. Live responses currently meter this route at 1 credit per request.
    /// </remarks>
    public Task<ApiResponseHip3OracleDiscoveryBounds> GetHip3OracleDiscoveryBounds(GetHip3OracleDiscoveryBoundsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/oracle/discovery-bounds/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip3OracleDiscoveryBounds>(),
            GetHip3OracleDiscoveryBoundsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get HIP-3 oracle external price
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResponseHip3OracleExternalPrice"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHip3OracleExternalPriceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the latest deployer-pushed external reference price and mark price for a HIP-3 market. Live responses currently meter this route at 1 credit per request.
    /// </remarks>
    public Task<ApiResponseHip3OracleExternalPrice> GetHip3OracleExternalPrice(GetHip3OracleExternalPriceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/hyperliquid/hip3/oracle/external-price/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [],
            [new HeaderParam("0xArchive-Version", request.XArchiveVersion0)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiResponseHip3OracleExternalPrice>(),
            GetHip3OracleExternalPriceError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
