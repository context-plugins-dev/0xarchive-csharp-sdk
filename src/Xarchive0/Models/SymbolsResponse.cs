using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// <c>/v1/symbols</c> without <c>0xArchive-Version</c>: the symbol entries under <c>symbols</c>, with <c>success</c> and <c>meta.request_id</c>. With <c>0xArchive-Version: 2026-10-01</c> see <c>SymbolsEnvelope</c>.
/// </summary>
public record SymbolsResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; } = true;

    [JsonPropertyName("symbols")]
    public required IReadOnlyList<SymbolEntry> Symbols
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("meta")]
    public required Meta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SymbolsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Symbols.ValueEquals(other.Symbols)
            && Meta.ValueEquals(other.Meta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Symbols);
        hash.AddValue(Meta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
