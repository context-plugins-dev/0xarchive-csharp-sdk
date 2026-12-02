namespace Xarchive0.Requests.Hip3BuilderPerpsOpenInterest;

/// <summary>
/// The inputs of the GetCurrentHip3OpenInterest operation.
/// </summary>
public sealed record GetCurrentHip3OpenInterestRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., km:US500, xyz:XYZ100). HIP-3 symbols are case-sensitive.
    /// </summary>
    public required string Symbol { get; init; }
}
