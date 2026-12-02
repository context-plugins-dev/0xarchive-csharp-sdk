namespace Xarchive0.Requests.LighterConvenience;

/// <summary>
/// The inputs of the GetLighterSummary operation.
/// </summary>
public sealed record GetLighterSummaryRequest
{
    /// <summary>
    /// Coin symbol (e.g., BTC, ETH)
    /// </summary>
    public required string Symbol { get; init; }
}
