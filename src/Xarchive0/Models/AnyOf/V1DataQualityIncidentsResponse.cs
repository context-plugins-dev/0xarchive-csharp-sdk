using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1DataQualityIncidentsResponseConverter))]
public record V1DataQualityIncidentsResponse
{
    private readonly Optional<Version20261001ListIncidents> _version20261001ListIncidentsValue;

    private readonly Optional<DefaultShapeListIncidents> _defaultShapeListIncidentsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1DataQualityIncidentsResponse(Optional<Version20261001ListIncidents> version20261001ListIncidentsValue,
        Optional<DefaultShapeListIncidents> defaultShapeListIncidentsValue,
        Optional<UnknownArm> unknownValue)
    {
        _version20261001ListIncidentsValue = version20261001ListIncidentsValue;
        _defaultShapeListIncidentsValue = defaultShapeListIncidentsValue;
        _unknownValue = unknownValue;
    }

    public static V1DataQualityIncidentsResponse Version20261001ListIncidents(Version20261001ListIncidents value) =>
        new(Optional<Version20261001ListIncidents>.Some(value), default, default);

    public static V1DataQualityIncidentsResponse DefaultShapeListIncidents(DefaultShapeListIncidents value) =>
        new(default, Optional<DefaultShapeListIncidents>.Some(value), default);

    internal static V1DataQualityIncidentsResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetVersion20261001ListIncidents([NotNullWhen(true)] out Version20261001ListIncidents? value) =>
        _version20261001ListIncidentsValue.TryGetValue(out value);

    public bool TryGetDefaultShapeListIncidents([NotNullWhen(true)] out DefaultShapeListIncidents? value) =>
        _defaultShapeListIncidentsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1DataQualityIncidentsResponse(Version20261001ListIncidents value) =>
        Version20261001ListIncidents(value);

    public static implicit operator V1DataQualityIncidentsResponse(DefaultShapeListIncidents value) =>
        DefaultShapeListIncidents(value);

    public TResult Match<TResult>(Func<Version20261001ListIncidents, TResult> onVersion20261001ListIncidents,
        Func<DefaultShapeListIncidents, TResult> onDefaultShapeListIncidents,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetVersion20261001ListIncidents(
                out var version20261001ListIncidentsValue) => onVersion20261001ListIncidents(
                version20261001ListIncidentsValue),
            _ when TryGetDefaultShapeListIncidents(
                out var defaultShapeListIncidentsValue) => onDefaultShapeListIncidents(defaultShapeListIncidentsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V1DataQualityIncidentsResponse)} holds no value.")
        };

    public void Match(Action<Version20261001ListIncidents> onVersion20261001ListIncidents,
        Action<DefaultShapeListIncidents> onDefaultShapeListIncidents,
        Action<JsonElement> otherwise)
    {
        if (TryGetVersion20261001ListIncidents(
            out var version20261001ListIncidentsValue)) onVersion20261001ListIncidents(
            version20261001ListIncidentsValue);
        else if (TryGetDefaultShapeListIncidents(out var defaultShapeListIncidentsValue)) onDefaultShapeListIncidents(
            defaultShapeListIncidentsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V1DataQualityIncidentsResponse)} holds no value.");
    }

    public virtual bool Equals(V1DataQualityIncidentsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetVersion20261001ListIncidents(out var value) => other.TryGetVersion20261001ListIncidents(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDefaultShapeListIncidents(out var value) => other.TryGetDefaultShapeListIncidents(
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

        if (TryGetVersion20261001ListIncidents(out var version20261001ListIncidentsValue))
        {
            hash.Add(0);
            hash.AddValue(version20261001ListIncidentsValue);
        }
        else if (TryGetDefaultShapeListIncidents(out var defaultShapeListIncidentsValue))
        {
            hash.Add(1);
            hash.AddValue(defaultShapeListIncidentsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1DataQualityIncidentsResponseConverter : JsonConverter<V1DataQualityIncidentsResponse>
{
    public override V1DataQualityIncidentsResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Version20261001ListIncidents>(
            root,
            options,
            out var version20261001ListIncidentsValue))
        {
            return V1DataQualityIncidentsResponse.Version20261001ListIncidents(version20261001ListIncidentsValue);
        }
        if (JsonSerializer.TryDeserialize<DefaultShapeListIncidents>(
            root,
            options,
            out var defaultShapeListIncidentsValue))
        {
            return V1DataQualityIncidentsResponse.DefaultShapeListIncidents(defaultShapeListIncidentsValue);
        }
        return V1DataQualityIncidentsResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        V1DataQualityIncidentsResponse value,
        JsonSerializerOptions options)
    {
        if (value.TryGetVersion20261001ListIncidents(out var version20261001ListIncidentsValue))
        {
            JsonSerializer.Serialize(writer, version20261001ListIncidentsValue, options);
        }
        else if (value.TryGetDefaultShapeListIncidents(out var defaultShapeListIncidentsValue))
        {
            JsonSerializer.Serialize(writer, defaultShapeListIncidentsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V1DataQualityIncidentsResponse)} contains no valid value to serialize.");
        }
    }
}
