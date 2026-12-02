namespace Xarchive0.Requests.Hip3BuilderPerpsOracle;

/// <summary>
/// The inputs of the GetHip3OracleDiscoveryBounds operation.
/// </summary>
public sealed record GetHip3OracleDiscoveryBoundsRequest
{
    /// <summary>
    /// HIP-3 symbol with builder prefix. Case-sensitive.
    /// </summary>
    public required string Symbol { get; init; }
}
