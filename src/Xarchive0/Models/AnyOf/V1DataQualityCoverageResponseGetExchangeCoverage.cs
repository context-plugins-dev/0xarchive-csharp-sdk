using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1DataQualityCoverageResponseGetExchangeCoverageConverter))]
public record V1DataQualityCoverageResponseGetExchangeCoverage
{
    private readonly Optional<Version20261001GetExchangeCoverage> _version20261001GetExchangeCoverageValue;

    private readonly Optional<DefaultShapeGetExchangeCoverage> _defaultShapeGetExchangeCoverageValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1DataQualityCoverageResponseGetExchangeCoverage(Optional<Version20261001GetExchangeCoverage> version20261001GetExchangeCoverageValue,
        Optional<DefaultShapeGetExchangeCoverage> defaultShapeGetExchangeCoverageValue,
        Optional<UnknownArm> unknownValue)
    {
        _version20261001GetExchangeCoverageValue = version20261001GetExchangeCoverageValue;
        _defaultShapeGetExchangeCoverageValue = defaultShapeGetExchangeCoverageValue;
        _unknownValue = unknownValue;
    }

    public static V1DataQualityCoverageResponseGetExchangeCoverage Version20261001GetExchangeCoverage(Version20261001GetExchangeCoverage value) =>
        new(Optional<Version20261001GetExchangeCoverage>.Some(value), default, default);

    public static V1DataQualityCoverageResponseGetExchangeCoverage DefaultShapeGetExchangeCoverage(DefaultShapeGetExchangeCoverage value) =>
        new(default, Optional<DefaultShapeGetExchangeCoverage>.Some(value), default);

    internal static V1DataQualityCoverageResponseGetExchangeCoverage Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetVersion20261001GetExchangeCoverage([NotNullWhen(true)] out Version20261001GetExchangeCoverage? value) =>
        _version20261001GetExchangeCoverageValue.TryGetValue(out value);

    public bool TryGetDefaultShapeGetExchangeCoverage([NotNullWhen(true)] out DefaultShapeGetExchangeCoverage? value) =>
        _defaultShapeGetExchangeCoverageValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1DataQualityCoverageResponseGetExchangeCoverage(Version20261001GetExchangeCoverage value) =>
        Version20261001GetExchangeCoverage(value);

    public static implicit operator V1DataQualityCoverageResponseGetExchangeCoverage(DefaultShapeGetExchangeCoverage value) =>
        DefaultShapeGetExchangeCoverage(value);

    public TResult Match<TResult>(Func<Version20261001GetExchangeCoverage, TResult> onVersion20261001GetExchangeCoverage,
        Func<DefaultShapeGetExchangeCoverage, TResult> onDefaultShapeGetExchangeCoverage,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetVersion20261001GetExchangeCoverage(
                out var version20261001GetExchangeCoverageValue) => onVersion20261001GetExchangeCoverage(
                version20261001GetExchangeCoverageValue),
            _ when TryGetDefaultShapeGetExchangeCoverage(
                out var defaultShapeGetExchangeCoverageValue) => onDefaultShapeGetExchangeCoverage(
                defaultShapeGetExchangeCoverageValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(V1DataQualityCoverageResponseGetExchangeCoverage)} holds no value.")
        };

    public void Match(Action<Version20261001GetExchangeCoverage> onVersion20261001GetExchangeCoverage,
        Action<DefaultShapeGetExchangeCoverage> onDefaultShapeGetExchangeCoverage,
        Action<JsonElement> otherwise)
    {
        if (TryGetVersion20261001GetExchangeCoverage(
            out var version20261001GetExchangeCoverageValue)) onVersion20261001GetExchangeCoverage(
            version20261001GetExchangeCoverageValue);
        else if (TryGetDefaultShapeGetExchangeCoverage(
            out var defaultShapeGetExchangeCoverageValue)) onDefaultShapeGetExchangeCoverage(
            defaultShapeGetExchangeCoverageValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(V1DataQualityCoverageResponseGetExchangeCoverage)} holds no value.");
    }

    public virtual bool Equals(V1DataQualityCoverageResponseGetExchangeCoverage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetVersion20261001GetExchangeCoverage(
                out var value) => other.TryGetVersion20261001GetExchangeCoverage(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDefaultShapeGetExchangeCoverage(out var value) => other.TryGetDefaultShapeGetExchangeCoverage(
                    out var otherValue)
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

        if (TryGetVersion20261001GetExchangeCoverage(out var version20261001GetExchangeCoverageValue))
        {
            hash.Add(0);
            hash.AddValue(version20261001GetExchangeCoverageValue);
        }
        else if (TryGetDefaultShapeGetExchangeCoverage(out var defaultShapeGetExchangeCoverageValue))
        {
            hash.Add(1);
            hash.AddValue(defaultShapeGetExchangeCoverageValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1DataQualityCoverageResponseGetExchangeCoverageConverter : JsonConverter<V1DataQualityCoverageResponseGetExchangeCoverage>
{
    public override V1DataQualityCoverageResponseGetExchangeCoverage Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Version20261001GetExchangeCoverage>(
            root,
            options,
            out var version20261001GetExchangeCoverageValue))
        {
            return V1DataQualityCoverageResponseGetExchangeCoverage.Version20261001GetExchangeCoverage(
                version20261001GetExchangeCoverageValue);
        }
        if (JsonSerializer.TryDeserialize<DefaultShapeGetExchangeCoverage>(
            root,
            options,
            out var defaultShapeGetExchangeCoverageValue))
        {
            return V1DataQualityCoverageResponseGetExchangeCoverage.DefaultShapeGetExchangeCoverage(
                defaultShapeGetExchangeCoverageValue);
        }
        return V1DataQualityCoverageResponseGetExchangeCoverage.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        V1DataQualityCoverageResponseGetExchangeCoverage value,
        JsonSerializerOptions options)
    {
        if (value.TryGetVersion20261001GetExchangeCoverage(out var version20261001GetExchangeCoverageValue))
        {
            JsonSerializer.Serialize(writer, version20261001GetExchangeCoverageValue, options);
        }
        else if (value.TryGetDefaultShapeGetExchangeCoverage(out var defaultShapeGetExchangeCoverageValue))
        {
            JsonSerializer.Serialize(writer, defaultShapeGetExchangeCoverageValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(V1DataQualityCoverageResponseGetExchangeCoverage)} contains no valid value to serialize.");
        }
    }
}
