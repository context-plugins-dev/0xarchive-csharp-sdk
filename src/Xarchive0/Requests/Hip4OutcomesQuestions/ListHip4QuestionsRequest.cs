using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Hip4OutcomesQuestions;

/// <summary>
/// The inputs of the ListHip4Questions operation.
/// </summary>
public sealed record ListHip4QuestionsRequest
{
    /// <summary>
    /// Question ID cursor for pagination.
    /// </summary>
    public long? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
