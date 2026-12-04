using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Leverage of a position.
/// </summary>
public record PositionLeverage
{
    /// <summary>
    /// Margin type: <c>cross</c>, <c>isolated</c>, or <c>unknown</c>. On Lighter this is the margin mode of the position.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Leverage multiple as a decimal string. Null when unknown (Lighter rows and as-of reconstructions).
    /// </summary>
    [JsonPropertyName("value")]
    public required string? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
