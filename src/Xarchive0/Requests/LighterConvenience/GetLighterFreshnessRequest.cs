namespace Xarchive0.Requests.LighterConvenience;

/// <summary>
/// The inputs of the GetLighterFreshness operation.
/// </summary>
public sealed record GetLighterFreshnessRequest
{
    /// <summary>
    /// Coin symbol (e.g., BTC, ETH)
    /// </summary>
    public required string Symbol { get; init; }
}
