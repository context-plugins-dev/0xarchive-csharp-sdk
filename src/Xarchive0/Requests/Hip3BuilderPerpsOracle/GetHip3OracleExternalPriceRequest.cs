namespace Xarchive0.Requests.Hip3BuilderPerpsOracle;

/// <summary>
/// The inputs of the GetHip3OracleExternalPrice operation.
/// </summary>
public sealed record GetHip3OracleExternalPriceRequest
{
    /// <summary>
    /// HIP-3 symbol with builder prefix. Case-sensitive.
    /// </summary>
    public required string Symbol { get; init; }
}
