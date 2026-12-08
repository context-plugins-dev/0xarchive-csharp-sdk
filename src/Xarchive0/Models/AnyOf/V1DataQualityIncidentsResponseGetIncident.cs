using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1DataQualityIncidentsResponseGetIncidentConverter))]
public record V1DataQualityIncidentsResponseGetIncident
{
    private readonly Optional<Version20261001GetIncident> _version20261001GetIncidentValue;

    private readonly Optional<DefaultShapeGetIncident> _defaultShapeGetIncidentValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1DataQualityIncidentsResponseGetIncident(Optional<Version20261001GetIncident> version20261001GetIncidentValue,
        Optional<DefaultShapeGetIncident> defaultShapeGetIncidentValue,
        Optional<UnknownArm> unknownValue)
    {
        _version20261001GetIncidentValue = version20261001GetIncidentValue;
        _defaultShapeGetIncidentValue = defaultShapeGetIncidentValue;
        _unknownValue = unknownValue;
    }

    public static V1DataQualityIncidentsResponseGetIncident Version20261001GetIncident(Version20261001GetIncident value) =>
        new(Optional<Version20261001GetIncident>.Some(value), default, default);

    public static V1DataQualityIncidentsResponseGetIncident DefaultShapeGetIncident(DefaultShapeGetIncident value) =>
        new(default, Optional<DefaultShapeGetIncident>.Some(value), default);

    internal static V1DataQualityIncidentsResponseGetIncident Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetVersion20261001GetIncident([NotNullWhen(true)] out Version20261001GetIncident? value) =>
        _version20261001GetIncidentValue.TryGetValue(out value);

    public bool TryGetDefaultShapeGetIncident([NotNullWhen(true)] out DefaultShapeGetIncident? value) =>
        _defaultShapeGetIncidentValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1DataQualityIncidentsResponseGetIncident(Version20261001GetIncident value) =>
        Version20261001GetIncident(value);

    public static implicit operator V1DataQualityIncidentsResponseGetIncident(DefaultShapeGetIncident value) =>
        DefaultShapeGetIncident(value);

    public TResult Match<TResult>(Func<Version20261001GetIncident, TResult> onVersion20261001GetIncident,
        Func<DefaultShapeGetIncident, TResult> onDefaultShapeGetIncident,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetVersion20261001GetIncident(
                out var version20261001GetIncidentValue) => onVersion20261001GetIncident(
                version20261001GetIncidentValue),
            _ when TryGetDefaultShapeGetIncident(out var defaultShapeGetIncidentValue) => onDefaultShapeGetIncident(
                defaultShapeGetIncidentValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(V1DataQualityIncidentsResponseGetIncident)} holds no value.")
        };

    public void Match(Action<Version20261001GetIncident> onVersion20261001GetIncident,
        Action<DefaultShapeGetIncident> onDefaultShapeGetIncident,
        Action<JsonElement> otherwise)
    {
        if (TryGetVersion20261001GetIncident(out var version20261001GetIncidentValue)) onVersion20261001GetIncident(
            version20261001GetIncidentValue);
        else if (TryGetDefaultShapeGetIncident(out var defaultShapeGetIncidentValue)) onDefaultShapeGetIncident(
            defaultShapeGetIncidentValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(V1DataQualityIncidentsResponseGetIncident)} holds no value.");
    }

    public virtual bool Equals(V1DataQualityIncidentsResponseGetIncident? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetVersion20261001GetIncident(out var value) => other.TryGetVersion20261001GetIncident(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDefaultShapeGetIncident(out var value) => other.TryGetDefaultShapeGetIncident(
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

        if (TryGetVersion20261001GetIncident(out var version20261001GetIncidentValue))
        {
            hash.Add(0);
            hash.AddValue(version20261001GetIncidentValue);
        }
        else if (TryGetDefaultShapeGetIncident(out var defaultShapeGetIncidentValue))
        {
            hash.Add(1);
            hash.AddValue(defaultShapeGetIncidentValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1DataQualityIncidentsResponseGetIncidentConverter : JsonConverter<V1DataQualityIncidentsResponseGetIncident>
{
    public override V1DataQualityIncidentsResponseGetIncident Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Version20261001GetIncident>(
            root,
            options,
            out var version20261001GetIncidentValue))
        {
            return V1DataQualityIncidentsResponseGetIncident.Version20261001GetIncident(
                version20261001GetIncidentValue);
        }
        if (JsonSerializer.TryDeserialize<DefaultShapeGetIncident>(root, options, out var defaultShapeGetIncidentValue))
        {
            return V1DataQualityIncidentsResponseGetIncident.DefaultShapeGetIncident(defaultShapeGetIncidentValue);
        }
        return V1DataQualityIncidentsResponseGetIncident.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        V1DataQualityIncidentsResponseGetIncident value,
        JsonSerializerOptions options)
    {
        if (value.TryGetVersion20261001GetIncident(out var version20261001GetIncidentValue))
        {
            JsonSerializer.Serialize(writer, version20261001GetIncidentValue, options);
        }
        else if (value.TryGetDefaultShapeGetIncident(out var defaultShapeGetIncidentValue))
        {
            JsonSerializer.Serialize(writer, defaultShapeGetIncidentValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(V1DataQualityIncidentsResponseGetIncident)} contains no valid value to serialize.");
        }
    }
}
