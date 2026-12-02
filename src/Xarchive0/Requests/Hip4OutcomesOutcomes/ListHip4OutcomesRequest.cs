using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Hip4OutcomesOutcomes;

/// <summary>
/// The inputs of the ListHip4Outcomes operation.
/// </summary>
public sealed record ListHip4OutcomesRequest
{
    /// <summary>
    /// Filter by settlement status. Omit to return both live and settled outcomes.
    /// </summary>
    public bool? IsSettled { get; init; }

    /// <summary>
    /// Cursor for pagination (use the value from previous response's <c>next_cursor</c>)
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
