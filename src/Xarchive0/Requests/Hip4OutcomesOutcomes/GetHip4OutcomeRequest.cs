namespace Xarchive0.Requests.Hip4OutcomesOutcomes;

/// <summary>
/// The inputs of the GetHip4Outcome operation.
/// </summary>
public sealed record GetHip4OutcomeRequest
{
    /// <summary>
    /// Numeric outcome ID (integer &gt;= 0). Each outcome has two sides: side 0 (Yes) and side 1 (No).
    /// </summary>
    public required long OutcomeId { get; init; }
}
