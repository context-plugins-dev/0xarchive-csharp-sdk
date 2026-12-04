using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record Web3VerifyRequest
{
    /// <summary>
    /// SIWE message returned by <c>/v1/auth/web3/challenge</c> and signed by the wallet.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 65-byte hex ECDSA signature, with or without 0x prefix.
    /// </summary>
    [JsonPropertyName("signature")]
    public required string Signature
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
