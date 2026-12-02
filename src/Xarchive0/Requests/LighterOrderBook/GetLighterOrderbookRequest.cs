namespace Xarchive0.Requests.LighterOrderBook;

/// <summary>
/// The inputs of the GetLighterOrderbook operation.
/// </summary>
public sealed record GetLighterOrderbookRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds. If not provided, returns latest snapshot.
    /// </summary>
    public long? Timestamp { get; init; }

    /// <summary>
    /// Requested price levels per side. The Lighter native L2 route includes all served levels.
    /// </summary>
    public int? Depth { get; init; }
}
