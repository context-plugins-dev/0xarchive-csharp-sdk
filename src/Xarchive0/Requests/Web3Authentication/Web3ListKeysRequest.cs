using Xarchive0.Models;

namespace Xarchive0.Requests.Web3Authentication;

/// <summary>
/// The inputs of the Web3ListKeys operation.
/// </summary>
public sealed record Web3ListKeysRequest
{
    public required Web3KeysRequest Body { get; init; }
}
