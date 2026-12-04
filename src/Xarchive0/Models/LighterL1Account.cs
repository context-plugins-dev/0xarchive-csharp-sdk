using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record LighterL1Account
{
    /// <summary>
    /// Lighter account index as a string.
    /// </summary>
    [JsonPropertyName("account_index")]
    public required string AccountIndex
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lighter account type as reported by Lighter.
    /// </summary>
    [JsonPropertyName("account_type")]
    public required int AccountType { get; init; }

    /// <summary>
    /// First time the account was seen.
    /// </summary>
    [JsonPropertyName("first_seen")]
    public required DateTimeOffset? FirstSeen { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
