using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Lighter accounts owned by an L1 address.
/// </summary>
public record ApiResponseLighterL1Accounts
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    /// <summary>
    /// Lighter mainnet accounts owned by one L1 address.
    /// </summary>
    [JsonPropertyName("data")]
    public required LighterL1Accounts Data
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
