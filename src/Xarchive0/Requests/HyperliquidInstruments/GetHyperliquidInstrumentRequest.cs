namespace Xarchive0.Requests.HyperliquidInstruments;

/// <summary>
/// The inputs of the GetHyperliquidInstrument operation.
/// </summary>
public sealed record GetHyperliquidInstrumentRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }
}
