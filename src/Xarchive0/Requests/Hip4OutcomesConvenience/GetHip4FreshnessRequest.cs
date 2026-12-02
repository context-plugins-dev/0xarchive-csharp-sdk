namespace Xarchive0.Requests.Hip4OutcomesConvenience;

/// <summary>
/// The inputs of the GetHip4Freshness operation.
/// </summary>
public sealed record GetHip4FreshnessRequest
{
    /// <summary>
    /// HIP-4 coin id (e.g., <c>0</c> for outcome 0 Yes side, <c>1</c> for No side). The <c>#</c>-prefixed form (<c>#0</c>, <c>#1</c>) is also accepted.
    /// </summary>
    public required string Symbol { get; init; }
}
