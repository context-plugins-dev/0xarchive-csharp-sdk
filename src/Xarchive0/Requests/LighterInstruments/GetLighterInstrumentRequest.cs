namespace Xarchive0.Requests.LighterInstruments;

/// <summary>
/// The inputs of the GetLighterInstrument operation.
/// </summary>
public sealed record GetLighterInstrumentRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., ETH, BTC)
    /// </summary>
    public required string Symbol { get; init; }
}
