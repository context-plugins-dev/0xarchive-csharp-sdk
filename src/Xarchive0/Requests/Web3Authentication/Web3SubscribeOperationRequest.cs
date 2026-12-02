using Xarchive0.Models;

namespace Xarchive0.Requests.Web3Authentication;

/// <summary>
/// The inputs of the Web3Subscribe operation.
/// </summary>
public sealed record Web3SubscribeOperationRequest
{
    /// <summary>
    /// Base64-encoded x402 v2 payment payload containing the EIP-3009 signed USDC transfer authorization. Omit on first request to receive payment details.
    /// </summary>
    public string? PaymentSignature { get; init; }

    public required Web3SubscribeRequest Body { get; init; }
}
