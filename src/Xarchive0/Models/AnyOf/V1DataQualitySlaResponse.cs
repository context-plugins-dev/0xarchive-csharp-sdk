using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1DataQualitySlaResponseConverter))]
public record V1DataQualitySlaResponse
{
    private readonly Optional<Version20261001GetSlaMetrics> _version20261001GetSlaMetricsValue;

    private readonly Optional<DefaultShapeGetSlaMetrics> _defaultShapeGetSlaMetricsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1DataQualitySlaResponse(Optional<Version20261001GetSlaMetrics> version20261001GetSlaMetricsValue,
        Optional<DefaultShapeGetSlaMetrics> defaultShapeGetSlaMetricsValue,
        Optional<UnknownArm> unknownValue)
    {
        _version20261001GetSlaMetricsValue = version20261001GetSlaMetricsValue;
        _defaultShapeGetSlaMetricsValue = defaultShapeGetSlaMetricsValue;
        _unknownValue = unknownValue;
    }

    public static V1DataQualitySlaResponse Version20261001GetSlaMetrics(Version20261001GetSlaMetrics value) =>
        new(Optional<Version20261001GetSlaMetrics>.Some(value), default, default);

    public static V1DataQualitySlaResponse DefaultShapeGetSlaMetrics(DefaultShapeGetSlaMetrics value) =>
        new(default, Optional<DefaultShapeGetSlaMetrics>.Some(value), default);

    internal static V1DataQualitySlaResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetVersion20261001GetSlaMetrics([NotNullWhen(true)] out Version20261001GetSlaMetrics? value) =>
        _version20261001GetSlaMetricsValue.TryGetValue(out value);

    public bool TryGetDefaultShapeGetSlaMetrics([NotNullWhen(true)] out DefaultShapeGetSlaMetrics? value) =>
        _defaultShapeGetSlaMetricsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1DataQualitySlaResponse(Version20261001GetSlaMetrics value) =>
        Version20261001GetSlaMetrics(value);

    public static implicit operator V1DataQualitySlaResponse(DefaultShapeGetSlaMetrics value) =>
        DefaultShapeGetSlaMetrics(value);

    public TResult Match<TResult>(Func<Version20261001GetSlaMetrics, TResult> onVersion20261001GetSlaMetrics,
        Func<DefaultShapeGetSlaMetrics, TResult> onDefaultShapeGetSlaMetrics,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetVersion20261001GetSlaMetrics(
                out var version20261001GetSlaMetricsValue) => onVersion20261001GetSlaMetrics(
                version20261001GetSlaMetricsValue),
            _ when TryGetDefaultShapeGetSlaMetrics(
                out var defaultShapeGetSlaMetricsValue) => onDefaultShapeGetSlaMetrics(defaultShapeGetSlaMetricsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V1DataQualitySlaResponse)} holds no value.")
        };

    public void Match(Action<Version20261001GetSlaMetrics> onVersion20261001GetSlaMetrics,
        Action<DefaultShapeGetSlaMetrics> onDefaultShapeGetSlaMetrics,
        Action<JsonElement> otherwise)
    {
        if (TryGetVersion20261001GetSlaMetrics(
            out var version20261001GetSlaMetricsValue)) onVersion20261001GetSlaMetrics(
            version20261001GetSlaMetricsValue);
        else if (TryGetDefaultShapeGetSlaMetrics(out var defaultShapeGetSlaMetricsValue)) onDefaultShapeGetSlaMetrics(
            defaultShapeGetSlaMetricsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V1DataQualitySlaResponse)} holds no value.");
    }

    public virtual bool Equals(V1DataQualitySlaResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetVersion20261001GetSlaMetrics(out var value) => other.TryGetVersion20261001GetSlaMetrics(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDefaultShapeGetSlaMetrics(out var value) => other.TryGetDefaultShapeGetSlaMetrics(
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

        if (TryGetVersion20261001GetSlaMetrics(out var version20261001GetSlaMetricsValue))
        {
            hash.Add(0);
            hash.AddValue(version20261001GetSlaMetricsValue);
        }
        else if (TryGetDefaultShapeGetSlaMetrics(out var defaultShapeGetSlaMetricsValue))
        {
            hash.Add(1);
            hash.AddValue(defaultShapeGetSlaMetricsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1DataQualitySlaResponseConverter : JsonConverter<V1DataQualitySlaResponse>
{
    public override V1DataQualitySlaResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Version20261001GetSlaMetrics>(
            root,
            options,
            out var version20261001GetSlaMetricsValue))
        {
            return V1DataQualitySlaResponse.Version20261001GetSlaMetrics(version20261001GetSlaMetricsValue);
        }
        if (JsonSerializer.TryDeserialize<DefaultShapeGetSlaMetrics>(
            root,
            options,
            out var defaultShapeGetSlaMetricsValue))
        {
            return V1DataQualitySlaResponse.DefaultShapeGetSlaMetrics(defaultShapeGetSlaMetricsValue);
        }
        return V1DataQualitySlaResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V1DataQualitySlaResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetVersion20261001GetSlaMetrics(out var version20261001GetSlaMetricsValue))
        {
            JsonSerializer.Serialize(writer, version20261001GetSlaMetricsValue, options);
        }
        else if (value.TryGetDefaultShapeGetSlaMetrics(out var defaultShapeGetSlaMetricsValue))
        {
            JsonSerializer.Serialize(writer, defaultShapeGetSlaMetricsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V1DataQualitySlaResponse)} contains no valid value to serialize.");
        }
    }
}
