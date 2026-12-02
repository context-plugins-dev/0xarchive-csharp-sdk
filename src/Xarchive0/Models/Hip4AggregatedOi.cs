using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Derived OI display fields combining both sides of a HIP-4 outcome. Currency is always <c>USDH</c> (Hyperliquid's stablecoin). Only populated on <c>/outcomes/{outcome_id}</c> (detail), NOT on <c>/outcomes</c> (list).
/// </summary>
public record Hip4AggregatedOi
{
    /// <summary>
    /// Latest open-interest contracts for side 0 (Yes)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("side0_open_interest_contracts")]
    public double? Side0OpenInterestContracts { get; init; }

    /// <summary>
    /// Latest open-interest contracts for side 1 (No)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("side1_open_interest_contracts")]
    public double? Side1OpenInterestContracts { get; init; }

    /// <summary>
    /// Display total: sum of side0 + side1 OI contracts. Use this for outcome-level OI dashboards.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome_display_open_interest_contracts")]
    public double? OutcomeDisplayOpenInterestContracts { get; init; }

    /// <summary>
    /// Paired-set supply: minimum of side0 and side1 OI contracts. Represents the count of fully collateralized Yes+No pairs in circulation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paired_set_supply_contracts")]
    public double? PairedSetSupplyContracts { get; init; }

    /// <summary>
    /// True when side0 OI equals side1 OI within tolerance. Parity should hold for binary outcomes; a sustained false value indicates ingestion drift.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("side_supply_parity")]
    public bool? SideSupplyParity { get; init; }

    /// <summary>
    /// Notional currency. Always <c>USDH</c> for HIP-4.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; } = "USDH";

    /// <summary>
    /// Latest timestamp across both sides
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("as_of")]
    public DateTimeOffset? AsOf { get; init; }

    /// <summary>
    /// Timestamp of the side 0 OI sample
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("side0_as_of")]
    public DateTimeOffset? Side0AsOf { get; init; }

    /// <summary>
    /// Timestamp of the side 1 OI sample
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("side1_as_of")]
    public DateTimeOffset? Side1AsOf { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
