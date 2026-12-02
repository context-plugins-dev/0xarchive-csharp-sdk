using Xarchive0.Models;

namespace Xarchive0.Requests.Web3Authentication;

/// <summary>
/// The inputs of the Web3RevokeKey operation.
/// </summary>
public sealed record Web3RevokeKeyRequest
{
    public required Web3RevokeRequest Body { get; init; }
}
