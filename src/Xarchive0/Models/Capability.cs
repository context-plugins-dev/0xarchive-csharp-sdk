using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One venue and datatype the API serves: its REST routes, WebSocket channels, live and replay availability, the first served instant, cadence, page limit and accepted intervals.
/// </summary>
public record Capability
{
    /// <summary>
    /// Venue, as <c>meta.venue</c> names it.
    /// </summary>
    [JsonPropertyName("venue")]
    public required Venue0XarchiveSystemApi Venue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Datatype identifier, stable across venues (for example <c>l2_orderbook</c>, <c>l2_full_depth</c>, <c>l4_diffs</c>, <c>l4_orders</c>, <c>trades</c>, <c>candles</c>, <c>funding</c>, <c>oi</c>, <c>liquidations</c>, <c>order_flow</c>, <c>positions</c>). New datatypes can be added; treat unknown values as opaque.
    /// </summary>
    [JsonPropertyName("datatype")]
    public required string Datatype
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// REST route templates that serve the datatype on this venue.
    /// </summary>
    [JsonPropertyName("rest_routes")]
    public required IReadOnlyList<string> RestRoutes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// WebSocket channels for this venue and datatype. Empty when the datatype is REST only.
    /// </summary>
    [JsonPropertyName("ws_channels")]
    public required IReadOnlyList<string> WsChannels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A WebSocket subscription streams it live.
    /// </summary>
    [JsonPropertyName("live")]
    public required bool Live { get; init; }

    /// <summary>
    /// A WebSocket replay serves its history.
    /// </summary>
    [JsonPropertyName("replay")]
    public required bool Replay { get; init; }

    /// <summary>
    /// First served instant, RFC 3339 UTC with milliseconds. Null where the datatype has no venue-wide floor; <c>/v1/symbols</c> gives per-symbol coverage.
    /// </summary>
    [JsonPropertyName("available_from")]
    public required DateTimeOffset? AvailableFrom { get; init; }

    /// <summary>
    /// <c>event</c>: one row per exchange event. <c>snapshot</c>: periodic state. <c>sample</c>: periodic metric readings. <c>interval</c>: buckets of the <c>interval</c> parameter. <c>reference</c>: catalog data.
    /// </summary>
    [JsonPropertyName("cadence")]
    public required Cadence Cadence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Largest <c>limit</c> one page accepts. Null when the route is not paged.
    /// </summary>
    [JsonPropertyName("page_limit")]
    public required int? PageLimit { get; init; }

    /// <summary>
    /// Values <c>interval</c> accepts. Empty when the datatype has no <c>interval</c> parameter.
    /// </summary>
    [JsonPropertyName("intervals")]
    public required IReadOnlyList<string> Intervals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Venue-specific notes, for example replay behaviour or a policy floor.
    /// </summary>
    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Capability? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Venue.ValueEquals(other.Venue)
            && Datatype.ValueEquals(other.Datatype)
            && RestRoutes.ValueEquals(other.RestRoutes)
            && WsChannels.ValueEquals(other.WsChannels)
            && Live.ValueEquals(other.Live)
            && Replay.ValueEquals(other.Replay)
            && AvailableFrom.ValueEquals(other.AvailableFrom)
            && Cadence.ValueEquals(other.Cadence)
            && PageLimit.ValueEquals(other.PageLimit)
            && Intervals.ValueEquals(other.Intervals)
            && Notes.ValueEquals(other.Notes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Venue);
        hash.AddValue(Datatype);
        hash.AddValue(RestRoutes);
        hash.AddValue(WsChannels);
        hash.AddValue(Live);
        hash.AddValue(Replay);
        hash.AddValue(AvailableFrom);
        hash.AddValue(Cadence);
        hash.AddValue(PageLimit);
        hash.AddValue(Intervals);
        hash.AddValue(Notes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
