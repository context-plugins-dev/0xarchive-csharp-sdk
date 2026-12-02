namespace Xarchive0.Requests.Hip3BuilderPerpsConvenience;

/// <summary>
/// The inputs of the GetHip3Freshness operation.
/// </summary>
public sealed record GetHip3FreshnessRequest
{
    /// <summary>
    /// HIP-3 symbol (case-sensitive, e.g., km:US500)
    /// </summary>
    public required string Symbol { get; init; }
}
