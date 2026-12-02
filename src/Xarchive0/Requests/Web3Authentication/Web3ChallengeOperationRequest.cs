using Xarchive0.Models;

namespace Xarchive0.Requests.Web3Authentication;

/// <summary>
/// The inputs of the Web3Challenge operation.
/// </summary>
public sealed record Web3ChallengeOperationRequest
{
    public required Web3ChallengeRequest Body { get; init; }
}
