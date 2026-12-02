namespace Xarchive0.Requests.Hip3BuilderPerpsInstruments;

/// <summary>
/// The inputs of the GetHip3Instrument operation.
/// </summary>
public sealed record GetHip3InstrumentRequest
{
    /// <summary>
    /// HIP-3 symbol name (e.g., km:US500, xyz:XYZ100). Case-sensitive.
    /// </summary>
    public required string Symbol { get; init; }
}
