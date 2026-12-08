using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Account summary. Hyperliquid and HIP-3 carry the perp clearinghouse fields of one account (HIP-3: one per dex). Lighter carries position aggregates only (<c>account_index</c>, totals, and counts). A total is null when any position in it has no mark, never a partial sum.
/// </summary>
public record AccountSummary
{
    /// <summary>
    /// Hour the row describes. Present on hourly history rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_ts")]
    public DateTimeOffset? SnapshotTs { get; init; }

    /// <summary>
    /// Lighter only: account index as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_index")]
    public string? AccountIndex { get; init; }

    /// <summary>
    /// HIP-3 only: dex the account summary belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dex")]
    public string? Dex { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: account value in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_value")]
    public string? AccountValue { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: cross-margin account value in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cross_account_value")]
    public string? CrossAccountValue { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: collateral in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collateral")]
    public string? Collateral { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: total margin used in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_margin_used")]
    public string? TotalMarginUsed { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: cross maintenance margin used in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cross_maintenance_margin_used")]
    public string? CrossMaintenanceMarginUsed { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: withdrawable amount in USD. Null outside the periods where it was captured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("withdrawable")]
    public string? Withdrawable { get; init; }

    /// <summary>
    /// Sum of absolute position values in USD.
    /// </summary>
    [JsonPropertyName("total_position_value")]
    public required string? TotalPositionValue { get; init; }

    /// <summary>
    /// Sum of unrealized PnL in USD.
    /// </summary>
    [JsonPropertyName("total_unrealized_pnl")]
    public required string? TotalUnrealizedPnl { get; init; }

    /// <summary>
    /// Value of long positions in USD.
    /// </summary>
    [JsonPropertyName("long_value")]
    public required string? LongValue { get; init; }

    /// <summary>
    /// Value of short positions in USD.
    /// </summary>
    [JsonPropertyName("short_value")]
    public required string? ShortValue { get; init; }

    /// <summary>
    /// Number of open positions.
    /// </summary>
    [JsonPropertyName("n_positions")]
    public required int NPositions { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: account abstraction mode, <c>standard</c>, <c>unified</c>, <c>portfolio</c>, <c>dex_abstraction</c>, or <c>unknown</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_mode")]
    public string? AccountMode { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: time the clearinghouse fields describe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_as_of")]
    public DateTimeOffset? SnapshotAsOf { get; init; }

    /// <summary>
    /// <c>complete</c>, <c>partial</c> (a total is null, or, on Hyperliquid and HIP-3, <c>account_value</c> and the other balances are null, as they are for an account that was not in the clearinghouse snapshot at <c>snapshot_as_of</c>), or <c>degraded</c>. Leverage does not affect it.
    /// </summary>
    [JsonPropertyName("quality")]
    public required string Quality
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
