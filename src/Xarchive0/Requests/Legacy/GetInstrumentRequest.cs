namespace Xarchive0.Requests.Legacy;

/// <summary>
/// The inputs of the GetInstrument operation.
/// </summary>
public sealed record GetInstrumentRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }
}
