namespace Xarchive0.Requests.Hip4OutcomesOutcomes;

/// <summary>
/// The inputs of the GetHip4OutcomeBySlug operation.
/// </summary>
public sealed record GetHip4OutcomeBySlugRequest
{
    /// <summary>
    /// HIP-4 outcome or side slug.
    /// </summary>
    public required string Slug { get; init; }
}
