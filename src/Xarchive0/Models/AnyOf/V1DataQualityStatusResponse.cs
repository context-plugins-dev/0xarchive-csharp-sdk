using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1DataQualityStatusResponseConverter))]
public record V1DataQualityStatusResponse
{
    private readonly Optional<Version20261001> _version20261001Value;

    private readonly Optional<DefaultShape> _defaultShapeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1DataQualityStatusResponse(Optional<Version20261001> version20261001Value,
        Optional<DefaultShape> defaultShapeValue,
        Optional<UnknownArm> unknownValue)
    {
        _version20261001Value = version20261001Value;
        _defaultShapeValue = defaultShapeValue;
        _unknownValue = unknownValue;
    }

    public static V1DataQualityStatusResponse Version20261001(Version20261001 value) =>
        new(Optional<Version20261001>.Some(value), default, default);

    public static V1DataQualityStatusResponse DefaultShape(DefaultShape value) =>
        new(default, Optional<DefaultShape>.Some(value), default);

    internal static V1DataQualityStatusResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetVersion20261001([NotNullWhen(true)] out Version20261001? value) =>
        _version20261001Value.TryGetValue(out value);

    public bool TryGetDefaultShape([NotNullWhen(true)] out DefaultShape? value) =>
        _defaultShapeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1DataQualityStatusResponse(Version20261001 value) => Version20261001(value);

    public static implicit operator V1DataQualityStatusResponse(DefaultShape value) => DefaultShape(value);

    public TResult Match<TResult>(Func<Version20261001, TResult> onVersion20261001,
        Func<DefaultShape, TResult> onDefaultShape,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetVersion20261001(out var version20261001Value) => onVersion20261001(version20261001Value),
            _ when TryGetDefaultShape(out var defaultShapeValue) => onDefaultShape(defaultShapeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V1DataQualityStatusResponse)} holds no value.")
        };

    public void Match(Action<Version20261001> onVersion20261001,
        Action<DefaultShape> onDefaultShape,
        Action<JsonElement> otherwise)
    {
        if (TryGetVersion20261001(out var version20261001Value)) onVersion20261001(version20261001Value);
        else if (TryGetDefaultShape(out var defaultShapeValue)) onDefaultShape(defaultShapeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V1DataQualityStatusResponse)} holds no value.");
    }

    public virtual bool Equals(V1DataQualityStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetVersion20261001(out var value) => other.TryGetVersion20261001(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDefaultShape(out var value) => other.TryGetDefaultShape(out var otherValue)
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

        if (TryGetVersion20261001(out var version20261001Value))
        {
            hash.Add(0);
            hash.AddValue(version20261001Value);
        }
        else if (TryGetDefaultShape(out var defaultShapeValue))
        {
            hash.Add(1);
            hash.AddValue(defaultShapeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1DataQualityStatusResponseConverter : JsonConverter<V1DataQualityStatusResponse>
{
    public override V1DataQualityStatusResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Version20261001>(root, options, out var version20261001Value))
        {
            return V1DataQualityStatusResponse.Version20261001(version20261001Value);
        }
        if (JsonSerializer.TryDeserialize<DefaultShape>(root, options, out var defaultShapeValue))
        {
            return V1DataQualityStatusResponse.DefaultShape(defaultShapeValue);
        }
        return V1DataQualityStatusResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V1DataQualityStatusResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetVersion20261001(out var version20261001Value))
        {
            JsonSerializer.Serialize(writer, version20261001Value, options);
        }
        else if (value.TryGetDefaultShape(out var defaultShapeValue))
        {
            JsonSerializer.Serialize(writer, defaultShapeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V1DataQualityStatusResponse)} contains no valid value to serialize.");
        }
    }
}
