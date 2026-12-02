namespace Xarchive0.Requests.Legacy;

/// <summary>
/// The inputs of the GetCurrentFunding operation.
/// </summary>
public sealed record GetCurrentFundingRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }
}
