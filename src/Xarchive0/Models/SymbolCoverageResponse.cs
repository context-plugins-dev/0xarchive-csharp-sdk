using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Per-symbol coverage response with gap detection
/// </summary>
public record SymbolCoverageResponse
{
    /// <summary>
    /// Exchange name
    /// </summary>
    [JsonPropertyName("exchange")]
    public required string Exchange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Symbol name
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("data_types")]
    public required IReadOnlyDictionary<string, SymbolDataTypeCoverage> DataTypes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SymbolCoverageResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Exchange.ValueEquals(other.Exchange)
            && Symbol.ValueEquals(other.Symbol)
            && DataTypes.ValueEquals(other.DataTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Exchange);
        hash.AddValue(Symbol);
        hash.AddValue(DataTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
