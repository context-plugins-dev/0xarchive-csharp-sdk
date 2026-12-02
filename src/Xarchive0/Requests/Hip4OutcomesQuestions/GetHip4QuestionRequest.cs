namespace Xarchive0.Requests.Hip4OutcomesQuestions;

/// <summary>
/// The inputs of the GetHip4Question operation.
/// </summary>
public sealed record GetHip4QuestionRequest
{
    /// <summary>
    /// Numeric HIP-4 question ID.
    /// </summary>
    public required long QuestionId { get; init; }
}
