using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Per-side spec nested in <c>Hip4OutcomeAggregate.side_specs</c>. One element per side (typically two: side 0 = Yes, side 1 = No).
/// </summary>
public record Hip4SideSpec
{
    /// <summary>
    /// Side index: 0 = Yes, 1 = No
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XArchiveHip4OutcomesInstrumentsApi Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human label for this side
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Coin identifier for this side. Returned in <c>#</c>-prefixed form. REST paths accept either the bare numeric id (e.g. <c>0</c>) or the <c>#</c>-prefixed form (e.g. <c>#0</c>).
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Public asset ID for this side
    /// </summary>
    [JsonPropertyName("asset_id")]
    public required long AssetId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
