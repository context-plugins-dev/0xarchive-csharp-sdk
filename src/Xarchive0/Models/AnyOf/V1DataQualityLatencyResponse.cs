using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1DataQualityLatencyResponseConverter))]
public record V1DataQualityLatencyResponse
{
    private readonly Optional<Version20261001GetLatencyMetrics> _version20261001GetLatencyMetricsValue;

    private readonly Optional<DefaultShapeGetLatencyMetrics> _defaultShapeGetLatencyMetricsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1DataQualityLatencyResponse(Optional<Version20261001GetLatencyMetrics> version20261001GetLatencyMetricsValue,
        Optional<DefaultShapeGetLatencyMetrics> defaultShapeGetLatencyMetricsValue,
        Optional<UnknownArm> unknownValue)
    {
        _version20261001GetLatencyMetricsValue = version20261001GetLatencyMetricsValue;
        _defaultShapeGetLatencyMetricsValue = defaultShapeGetLatencyMetricsValue;
        _unknownValue = unknownValue;
    }

    public static V1DataQualityLatencyResponse Version20261001GetLatencyMetrics(Version20261001GetLatencyMetrics value) =>
        new(Optional<Version20261001GetLatencyMetrics>.Some(value), default, default);

    public static V1DataQualityLatencyResponse DefaultShapeGetLatencyMetrics(DefaultShapeGetLatencyMetrics value) =>
        new(default, Optional<DefaultShapeGetLatencyMetrics>.Some(value), default);

    internal static V1DataQualityLatencyResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetVersion20261001GetLatencyMetrics([NotNullWhen(true)] out Version20261001GetLatencyMetrics? value) =>
        _version20261001GetLatencyMetricsValue.TryGetValue(out value);

    public bool TryGetDefaultShapeGetLatencyMetrics([NotNullWhen(true)] out DefaultShapeGetLatencyMetrics? value) =>
        _defaultShapeGetLatencyMetricsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1DataQualityLatencyResponse(Version20261001GetLatencyMetrics value) =>
        Version20261001GetLatencyMetrics(value);

    public static implicit operator V1DataQualityLatencyResponse(DefaultShapeGetLatencyMetrics value) =>
        DefaultShapeGetLatencyMetrics(value);

    public TResult Match<TResult>(Func<Version20261001GetLatencyMetrics, TResult> onVersion20261001GetLatencyMetrics,
        Func<DefaultShapeGetLatencyMetrics, TResult> onDefaultShapeGetLatencyMetrics,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetVersion20261001GetLatencyMetrics(
                out var version20261001GetLatencyMetricsValue) => onVersion20261001GetLatencyMetrics(
                version20261001GetLatencyMetricsValue),
            _ when TryGetDefaultShapeGetLatencyMetrics(
                out var defaultShapeGetLatencyMetricsValue) => onDefaultShapeGetLatencyMetrics(
                defaultShapeGetLatencyMetricsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V1DataQualityLatencyResponse)} holds no value.")
        };

    public void Match(Action<Version20261001GetLatencyMetrics> onVersion20261001GetLatencyMetrics,
        Action<DefaultShapeGetLatencyMetrics> onDefaultShapeGetLatencyMetrics,
        Action<JsonElement> otherwise)
    {
        if (TryGetVersion20261001GetLatencyMetrics(
            out var version20261001GetLatencyMetricsValue)) onVersion20261001GetLatencyMetrics(
            version20261001GetLatencyMetricsValue);
        else if (TryGetDefaultShapeGetLatencyMetrics(
            out var defaultShapeGetLatencyMetricsValue)) onDefaultShapeGetLatencyMetrics(
            defaultShapeGetLatencyMetricsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V1DataQualityLatencyResponse)} holds no value.");
    }

    public virtual bool Equals(V1DataQualityLatencyResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetVersion20261001GetLatencyMetrics(
                out var value) => other.TryGetVersion20261001GetLatencyMetrics(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDefaultShapeGetLatencyMetrics(out var value) => other.TryGetDefaultShapeGetLatencyMetrics(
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

        if (TryGetVersion20261001GetLatencyMetrics(out var version20261001GetLatencyMetricsValue))
        {
            hash.Add(0);
            hash.AddValue(version20261001GetLatencyMetricsValue);
        }
        else if (TryGetDefaultShapeGetLatencyMetrics(out var defaultShapeGetLatencyMetricsValue))
        {
            hash.Add(1);
            hash.AddValue(defaultShapeGetLatencyMetricsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1DataQualityLatencyResponseConverter : JsonConverter<V1DataQualityLatencyResponse>
{
    public override V1DataQualityLatencyResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Version20261001GetLatencyMetrics>(
            root,
            options,
            out var version20261001GetLatencyMetricsValue))
        {
            return V1DataQualityLatencyResponse.Version20261001GetLatencyMetrics(version20261001GetLatencyMetricsValue);
        }
        if (JsonSerializer.TryDeserialize<DefaultShapeGetLatencyMetrics>(
            root,
            options,
            out var defaultShapeGetLatencyMetricsValue))
        {
            return V1DataQualityLatencyResponse.DefaultShapeGetLatencyMetrics(defaultShapeGetLatencyMetricsValue);
        }
        return V1DataQualityLatencyResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V1DataQualityLatencyResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetVersion20261001GetLatencyMetrics(out var version20261001GetLatencyMetricsValue))
        {
            JsonSerializer.Serialize(writer, version20261001GetLatencyMetricsValue, options);
        }
        else if (value.TryGetDefaultShapeGetLatencyMetrics(out var defaultShapeGetLatencyMetricsValue))
        {
            JsonSerializer.Serialize(writer, defaultShapeGetLatencyMetricsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V1DataQualityLatencyResponse)} contains no valid value to serialize.");
        }
    }
}
