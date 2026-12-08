using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1DataQualityCoverageResponseConverter))]
public record V1DataQualityCoverageResponse
{
    private readonly Optional<Version20261001GetDataQualityCoverage> _version20261001GetDataQualityCoverageValue;

    private readonly Optional<DefaultShapeGetDataQualityCoverage> _defaultShapeGetDataQualityCoverageValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1DataQualityCoverageResponse(Optional<Version20261001GetDataQualityCoverage> version20261001GetDataQualityCoverageValue,
        Optional<DefaultShapeGetDataQualityCoverage> defaultShapeGetDataQualityCoverageValue,
        Optional<UnknownArm> unknownValue)
    {
        _version20261001GetDataQualityCoverageValue = version20261001GetDataQualityCoverageValue;
        _defaultShapeGetDataQualityCoverageValue = defaultShapeGetDataQualityCoverageValue;
        _unknownValue = unknownValue;
    }

    public static V1DataQualityCoverageResponse Version20261001GetDataQualityCoverage(Version20261001GetDataQualityCoverage value) =>
        new(Optional<Version20261001GetDataQualityCoverage>.Some(value), default, default);

    public static V1DataQualityCoverageResponse DefaultShapeGetDataQualityCoverage(DefaultShapeGetDataQualityCoverage value) =>
        new(default, Optional<DefaultShapeGetDataQualityCoverage>.Some(value), default);

    internal static V1DataQualityCoverageResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetVersion20261001GetDataQualityCoverage([NotNullWhen(true)] out Version20261001GetDataQualityCoverage? value) =>
        _version20261001GetDataQualityCoverageValue.TryGetValue(out value);

    public bool TryGetDefaultShapeGetDataQualityCoverage([NotNullWhen(true)] out DefaultShapeGetDataQualityCoverage? value) =>
        _defaultShapeGetDataQualityCoverageValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1DataQualityCoverageResponse(Version20261001GetDataQualityCoverage value) =>
        Version20261001GetDataQualityCoverage(value);

    public static implicit operator V1DataQualityCoverageResponse(DefaultShapeGetDataQualityCoverage value) =>
        DefaultShapeGetDataQualityCoverage(value);

    public TResult Match<TResult>(Func<Version20261001GetDataQualityCoverage, TResult> onVersion20261001GetDataQualityCoverage,
        Func<DefaultShapeGetDataQualityCoverage, TResult> onDefaultShapeGetDataQualityCoverage,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetVersion20261001GetDataQualityCoverage(
                out var version20261001GetDataQualityCoverageValue) => onVersion20261001GetDataQualityCoverage(
                version20261001GetDataQualityCoverageValue),
            _ when TryGetDefaultShapeGetDataQualityCoverage(
                out var defaultShapeGetDataQualityCoverageValue) => onDefaultShapeGetDataQualityCoverage(
                defaultShapeGetDataQualityCoverageValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V1DataQualityCoverageResponse)} holds no value.")
        };

    public void Match(Action<Version20261001GetDataQualityCoverage> onVersion20261001GetDataQualityCoverage,
        Action<DefaultShapeGetDataQualityCoverage> onDefaultShapeGetDataQualityCoverage,
        Action<JsonElement> otherwise)
    {
        if (TryGetVersion20261001GetDataQualityCoverage(
            out var version20261001GetDataQualityCoverageValue)) onVersion20261001GetDataQualityCoverage(
            version20261001GetDataQualityCoverageValue);
        else if (TryGetDefaultShapeGetDataQualityCoverage(
            out var defaultShapeGetDataQualityCoverageValue)) onDefaultShapeGetDataQualityCoverage(
            defaultShapeGetDataQualityCoverageValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V1DataQualityCoverageResponse)} holds no value.");
    }

    public virtual bool Equals(V1DataQualityCoverageResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetVersion20261001GetDataQualityCoverage(
                out var value) => other.TryGetVersion20261001GetDataQualityCoverage(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDefaultShapeGetDataQualityCoverage(
                out var value) => other.TryGetDefaultShapeGetDataQualityCoverage(out var otherValue)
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

        if (TryGetVersion20261001GetDataQualityCoverage(out var version20261001GetDataQualityCoverageValue))
        {
            hash.Add(0);
            hash.AddValue(version20261001GetDataQualityCoverageValue);
        }
        else if (TryGetDefaultShapeGetDataQualityCoverage(out var defaultShapeGetDataQualityCoverageValue))
        {
            hash.Add(1);
            hash.AddValue(defaultShapeGetDataQualityCoverageValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1DataQualityCoverageResponseConverter : JsonConverter<V1DataQualityCoverageResponse>
{
    public override V1DataQualityCoverageResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Version20261001GetDataQualityCoverage>(
            root,
            options,
            out var version20261001GetDataQualityCoverageValue))
        {
            return V1DataQualityCoverageResponse.Version20261001GetDataQualityCoverage(
                version20261001GetDataQualityCoverageValue);
        }
        if (JsonSerializer.TryDeserialize<DefaultShapeGetDataQualityCoverage>(
            root,
            options,
            out var defaultShapeGetDataQualityCoverageValue))
        {
            return V1DataQualityCoverageResponse.DefaultShapeGetDataQualityCoverage(
                defaultShapeGetDataQualityCoverageValue);
        }
        return V1DataQualityCoverageResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        V1DataQualityCoverageResponse value,
        JsonSerializerOptions options)
    {
        if (value.TryGetVersion20261001GetDataQualityCoverage(out var version20261001GetDataQualityCoverageValue))
        {
            JsonSerializer.Serialize(writer, version20261001GetDataQualityCoverageValue, options);
        }
        else if (value.TryGetDefaultShapeGetDataQualityCoverage(out var defaultShapeGetDataQualityCoverageValue))
        {
            JsonSerializer.Serialize(writer, defaultShapeGetDataQualityCoverageValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V1DataQualityCoverageResponse)} contains no valid value to serialize.");
        }
    }
}
