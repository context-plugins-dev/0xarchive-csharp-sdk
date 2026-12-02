namespace Xarchive0.Requests.Hip3BuilderPerpsConvenience;

/// <summary>
/// The inputs of the GetHip3Summary operation.
/// </summary>
public sealed record GetHip3SummaryRequest
{
    /// <summary>
    /// HIP-3 symbol (case-sensitive, e.g., km:US500)
    /// </summary>
    public required string Symbol { get; init; }
}
