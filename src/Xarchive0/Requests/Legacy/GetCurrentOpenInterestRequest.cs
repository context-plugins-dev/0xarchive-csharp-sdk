namespace Xarchive0.Requests.Legacy;

/// <summary>
/// The inputs of the GetCurrentOpenInterest operation.
/// </summary>
public sealed record GetCurrentOpenInterestRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }
}
