using Xarchive0.Models;

namespace Xarchive0.Requests.Web3Authentication;

/// <summary>
/// The inputs of the Web3Verify operation.
/// </summary>
public sealed record Web3VerifyOperationRequest
{
    public required Web3VerifyRequest Body { get; init; }
}
