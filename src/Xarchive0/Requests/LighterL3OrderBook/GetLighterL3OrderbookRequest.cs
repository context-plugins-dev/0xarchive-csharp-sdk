namespace Xarchive0.Requests.LighterL3OrderBook;

/// <summary>
/// The inputs of the GetLighterL3Orderbook operation.
/// </summary>
public sealed record GetLighterL3OrderbookRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds for the requested Lighter snapshot. If omitted, returns the latest snapshot. ISO 8601 strings are rejected.
    /// </summary>
    public long? Timestamp { get; init; }

    /// <summary>
    /// Optional numeric Lighter account index filter.
    /// </summary>
    public long? Account { get; init; }

    /// <summary>
    /// Optional maximum number of resting orders returned per side. Values are clamped to the 1–250 ingestion cap.
    /// </summary>
    public long? Depth { get; init; }
}
