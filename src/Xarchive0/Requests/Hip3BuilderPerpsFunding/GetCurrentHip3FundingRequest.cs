namespace Xarchive0.Requests.Hip3BuilderPerpsFunding;

/// <summary>
/// The inputs of the GetCurrentHip3Funding operation.
/// </summary>
public sealed record GetCurrentHip3FundingRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., km:US500, xyz:XYZ100). HIP-3 symbols are case-sensitive.
    /// </summary>
    public required string Symbol { get; init; }
}
