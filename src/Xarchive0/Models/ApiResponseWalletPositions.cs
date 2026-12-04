using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Positions of one wallet or account.
/// </summary>
public record ApiResponseWalletPositions
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    /// <summary>
    /// Positions of one wallet or account at one instant.
    /// </summary>
    [JsonPropertyName("data")]
    public required WalletPositions Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Response metadata of the account positions routes. Every instant is RFC 3339 UTC with milliseconds and comes from the data, never the request time.
    /// </summary>
    [JsonPropertyName("meta")]
    public required PositionsMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
