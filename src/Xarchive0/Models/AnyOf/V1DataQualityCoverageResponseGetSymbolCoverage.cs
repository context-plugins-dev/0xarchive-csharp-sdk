using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1DataQualityCoverageResponseGetSymbolCoverageConverter))]
public record V1DataQualityCoverageResponseGetSymbolCoverage
{
    private readonly Optional<DefaultShapeGetSymbolCoverage> _defaultShapeGetSymbolCoverageValue;

    private readonly Optional<Version20261001GetSymbolCoverage> _version20261001GetSymbolCoverageValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1DataQualityCoverageResponseGetSymbolCoverage(Optional<DefaultShapeGetSymbolCoverage> defaultShapeGetSymbolCoverageValue,
        Optional<Version20261001GetSymbolCoverage> version20261001GetSymbolCoverageValue,
        Optional<UnknownArm> unknownValue)
    {
        _defaultShapeGetSymbolCoverageValue = defaultShapeGetSymbolCoverageValue;
        _version20261001GetSymbolCoverageValue = version20261001GetSymbolCoverageValue;
        _unknownValue = unknownValue;
    }

    public static V1DataQualityCoverageResponseGetSymbolCoverage DefaultShapeGetSymbolCoverage(DefaultShapeGetSymbolCoverage value) =>
        new(Optional<DefaultShapeGetSymbolCoverage>.Some(value), default, default);

    public static V1DataQualityCoverageResponseGetSymbolCoverage Version20261001GetSymbolCoverage(Version20261001GetSymbolCoverage value) =>
        new(default, Optional<Version20261001GetSymbolCoverage>.Some(value), default);

    internal static V1DataQualityCoverageResponseGetSymbolCoverage Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetDefaultShapeGetSymbolCoverage([NotNullWhen(true)] out DefaultShapeGetSymbolCoverage? value) =>
        _defaultShapeGetSymbolCoverageValue.TryGetValue(out value);

    public bool TryGetVersion20261001GetSymbolCoverage([NotNullWhen(true)] out Version20261001GetSymbolCoverage? value) =>
        _version20261001GetSymbolCoverageValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1DataQualityCoverageResponseGetSymbolCoverage(DefaultShapeGetSymbolCoverage value) =>
        DefaultShapeGetSymbolCoverage(value);

    public static implicit operator V1DataQualityCoverageResponseGetSymbolCoverage(Version20261001GetSymbolCoverage value) =>
        Version20261001GetSymbolCoverage(value);

    public TResult Match<TResult>(Func<DefaultShapeGetSymbolCoverage, TResult> onDefaultShapeGetSymbolCoverage,
        Func<Version20261001GetSymbolCoverage, TResult> onVersion20261001GetSymbolCoverage,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDefaultShapeGetSymbolCoverage(
                out var defaultShapeGetSymbolCoverageValue) => onDefaultShapeGetSymbolCoverage(
                defaultShapeGetSymbolCoverageValue),
            _ when TryGetVersion20261001GetSymbolCoverage(
                out var version20261001GetSymbolCoverageValue) => onVersion20261001GetSymbolCoverage(
                version20261001GetSymbolCoverageValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(V1DataQualityCoverageResponseGetSymbolCoverage)} holds no value.")
        };

    public void Match(Action<DefaultShapeGetSymbolCoverage> onDefaultShapeGetSymbolCoverage,
        Action<Version20261001GetSymbolCoverage> onVersion20261001GetSymbolCoverage,
        Action<JsonElement> otherwise)
    {
        if (TryGetDefaultShapeGetSymbolCoverage(
            out var defaultShapeGetSymbolCoverageValue)) onDefaultShapeGetSymbolCoverage(
            defaultShapeGetSymbolCoverageValue);
        else if (TryGetVersion20261001GetSymbolCoverage(
            out var version20261001GetSymbolCoverageValue)) onVersion20261001GetSymbolCoverage(
            version20261001GetSymbolCoverageValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(V1DataQualityCoverageResponseGetSymbolCoverage)} holds no value.");
    }

    public virtual bool Equals(V1DataQualityCoverageResponseGetSymbolCoverage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetDefaultShapeGetSymbolCoverage(out var value) => other.TryGetDefaultShapeGetSymbolCoverage(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetVersion20261001GetSymbolCoverage(
                out var value) => other.TryGetVersion20261001GetSymbolCoverage(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetDefaultShapeGetSymbolCoverage(out var defaultShapeGetSymbolCoverageValue))
        {
            hash.Add(0);
            hash.AddValue(defaultShapeGetSymbolCoverageValue);
        }
        else if (TryGetVersion20261001GetSymbolCoverage(out var version20261001GetSymbolCoverageValue))
        {
            hash.Add(1);
            hash.AddValue(version20261001GetSymbolCoverageValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1DataQualityCoverageResponseGetSymbolCoverageConverter : JsonConverter<V1DataQualityCoverageResponseGetSymbolCoverage>
{
    public override V1DataQualityCoverageResponseGetSymbolCoverage Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<DefaultShapeGetSymbolCoverage>(
            root,
            options,
            out var defaultShapeGetSymbolCoverageValue))
        {
            return V1DataQualityCoverageResponseGetSymbolCoverage.DefaultShapeGetSymbolCoverage(
                defaultShapeGetSymbolCoverageValue);
        }
        if (JsonSerializer.TryDeserialize<Version20261001GetSymbolCoverage>(
            root,
            options,
            out var version20261001GetSymbolCoverageValue))
        {
            return V1DataQualityCoverageResponseGetSymbolCoverage.Version20261001GetSymbolCoverage(
                version20261001GetSymbolCoverageValue);
        }
        return V1DataQualityCoverageResponseGetSymbolCoverage.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        V1DataQualityCoverageResponseGetSymbolCoverage value,
        JsonSerializerOptions options)
    {
        if (value.TryGetDefaultShapeGetSymbolCoverage(out var defaultShapeGetSymbolCoverageValue))
        {
            JsonSerializer.Serialize(writer, defaultShapeGetSymbolCoverageValue, options);
        }
        else if (value.TryGetVersion20261001GetSymbolCoverage(out var version20261001GetSymbolCoverageValue))
        {
            JsonSerializer.Serialize(writer, version20261001GetSymbolCoverageValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(V1DataQualityCoverageResponseGetSymbolCoverage)} contains no valid value to serialize.");
        }
    }
}
