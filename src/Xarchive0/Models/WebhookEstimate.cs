using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// How often a would-be subscription would have fired over the requested window. Nothing is stored and no delivery is sent.
/// </summary>
public record WebhookEstimate
{
    /// <summary>
    /// Event type that was evaluated.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The window a preview vouches for. It can start later than the one that was asked for when a scan reached its row cap.
    /// </summary>
    [JsonPropertyName("window")]
    public required WebhookPreviewWindow Window
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Days the answer covers. Shorter than requested when the event type carries a shorter cap.
    /// </summary>
    [JsonPropertyName("days")]
    public required long Days { get; init; }

    /// <summary>
    /// Occurrences that would have been delivered across the window.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>
    /// One entry per day, oldest first, zero filled. The last entry ends at the moment of the request.
    /// </summary>
    [JsonPropertyName("per_day")]
    public required IReadOnlyList<WebhookEstimateDayCount> PerDay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Median deliveries a day across the window.
    /// </summary>
    [JsonPropertyName("per_day_p50")]
    public required double PerDayP50 { get; init; }

    /// <summary>
    /// Busiest day in the window.
    /// </summary>
    [JsonPropertyName("per_day_max")]
    public required long PerDayMax { get; init; }

    /// <summary>
    /// The metric the ladder and the distribution are about. Null when the type has none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primary_metric")]
    public string? PrimaryMetric { get; init; }

    /// <summary>
    /// Ascending. Empty when there is no primary metric.
    /// </summary>
    [JsonPropertyName("ladder")]
    public required IReadOnlyList<WebhookEstimateRung> Ladder
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Quantiles of the primary metric. Null when the type has no primary metric or nothing matched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("distribution")]
    public WebhookEstimateDistribution? Distribution { get; init; }

    /// <summary>
    /// Newest matches first, in the same shape the dry-run returns.
    /// </summary>
    [JsonPropertyName("sample")]
    public required IReadOnlyList<WebhookPreviewOccurrence> Sample
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How the estimate was produced, so the numbers can be read for what they are.
    /// </summary>
    [JsonPropertyName("basis")]
    public required WebhookEstimateBasis Basis
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebhookEstimate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventType.ValueEquals(other.EventType)
            && Window.ValueEquals(other.Window)
            && Days.ValueEquals(other.Days)
            && Total.ValueEquals(other.Total)
            && PerDay.ValueEquals(other.PerDay)
            && PerDayP50.ValueEquals(other.PerDayP50)
            && PerDayMax.ValueEquals(other.PerDayMax)
            && PrimaryMetric.ValueEquals(other.PrimaryMetric)
            && Ladder.ValueEquals(other.Ladder)
            && Distribution.ValueEquals(other.Distribution)
            && Sample.ValueEquals(other.Sample)
            && Basis.ValueEquals(other.Basis)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventType);
        hash.AddValue(Window);
        hash.AddValue(Days);
        hash.AddValue(Total);
        hash.AddValue(PerDay);
        hash.AddValue(PerDayP50);
        hash.AddValue(PerDayMax);
        hash.AddValue(PrimaryMetric);
        hash.AddValue(Ladder);
        hash.AddValue(Distribution);
        hash.AddValue(Sample);
        hash.AddValue(Basis);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
