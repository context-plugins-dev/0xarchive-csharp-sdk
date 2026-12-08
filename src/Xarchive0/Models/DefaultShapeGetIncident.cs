using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Without <c>0xArchive-Version</c>: the route's own object plus <c>success</c> and <c>meta.request_id</c>.
/// </summary>
public record DefaultShapeGetIncident
{
    /// <summary>
    /// Unique incident ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusOpen? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severity")]
    public Severity? Severity { get; init; }

    /// <summary>
    /// Affected exchange
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exchange")]
    public string? Exchange { get; init; }

    /// <summary>
    /// Affected data types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data_types")]
    public IReadOnlyList<string>? DataTypes { get; init; }

    /// <summary>
    /// Affected symbols
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symbols_affected")]
    public IReadOnlyList<string>? SymbolsAffected { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("started_at")]
    public DateTimeOffset? StartedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolved_at")]
    public DateTimeOffset? ResolvedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration_minutes")]
    public int? DurationMinutes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("root_cause")]
    public string? RootCause { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolution")]
    public string? Resolution { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("records_affected")]
    public long? RecordsAffected { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("records_recovered")]
    public long? RecordsRecovered { get; init; }

    [JsonPropertyName("success")]
    public bool Success { get; } = true;

    [JsonPropertyName("meta")]
    public required Meta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DefaultShapeGetIncident? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && Severity.ValueEquals(other.Severity)
            && Exchange.ValueEquals(other.Exchange)
            && DataTypes.ValueEquals(other.DataTypes)
            && SymbolsAffected.ValueEquals(other.SymbolsAffected)
            && StartedAt.ValueEquals(other.StartedAt)
            && ResolvedAt.ValueEquals(other.ResolvedAt)
            && DurationMinutes.ValueEquals(other.DurationMinutes)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && RootCause.ValueEquals(other.RootCause)
            && Resolution.ValueEquals(other.Resolution)
            && RecordsAffected.ValueEquals(other.RecordsAffected)
            && RecordsRecovered.ValueEquals(other.RecordsRecovered)
            && Success.ValueEquals(other.Success)
            && Meta.ValueEquals(other.Meta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(Severity);
        hash.AddValue(Exchange);
        hash.AddValue(DataTypes);
        hash.AddValue(SymbolsAffected);
        hash.AddValue(StartedAt);
        hash.AddValue(ResolvedAt);
        hash.AddValue(DurationMinutes);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(RootCause);
        hash.AddValue(Resolution);
        hash.AddValue(RecordsAffected);
        hash.AddValue(RecordsRecovered);
        hash.AddValue(Success);
        hash.AddValue(Meta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
