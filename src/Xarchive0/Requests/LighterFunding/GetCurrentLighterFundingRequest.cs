namespace Xarchive0.Requests.LighterFunding;

/// <summary>
/// The inputs of the GetCurrentLighterFunding operation.
/// </summary>
public sealed record GetCurrentLighterFundingRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., ETH, BTC)
    /// </summary>
    public required string Symbol { get; init; }
}
