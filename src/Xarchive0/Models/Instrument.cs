using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Trading instrument specification (Hyperliquid)
/// </summary>
public record Instrument
{
    /// <summary>
    /// Instrument symbol
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Size decimal precision
    /// </summary>
    [JsonPropertyName("sz_decimals")]
    public required int SzDecimals { get; init; }

    /// <summary>
    /// Maximum leverage allowed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_leverage")]
    public int? MaxLeverage { get; init; }

    /// <summary>
    /// If true, only isolated margin mode is allowed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("only_isolated")]
    public bool? OnlyIsolated { get; init; }

    /// <summary>
    /// Type of instrument
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instrument_type")]
    public InstrumentType? InstrumentType { get; init; }

    /// <summary>
    /// Whether the instrument is currently tradeable
    /// </summary>
    [JsonPropertyName("is_active")]
    public required bool IsActive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
