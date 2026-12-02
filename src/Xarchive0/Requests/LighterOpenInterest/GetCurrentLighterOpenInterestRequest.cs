namespace Xarchive0.Requests.LighterOpenInterest;

/// <summary>
/// The inputs of the GetCurrentLighterOpenInterest operation.
/// </summary>
public sealed record GetCurrentLighterOpenInterestRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., ETH, BTC)
    /// </summary>
    public required string Symbol { get; init; }
}
