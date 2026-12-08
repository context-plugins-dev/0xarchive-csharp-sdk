using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

/// <summary>
/// Queue-join time: when the order joined the queue at its price. By default an integer, Unix milliseconds. <c>0</c> when unknown. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision (<c>null</c> when unknown), and the integer moves to <c>timestamp_ms</c>.
/// </summary>
[JsonConverter(typeof(Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApiConverter))]
public record Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi
{
    private readonly Optional<DateTimeOffset?> _dateTimeValue;

    private readonly Optional<long> _longValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi(Optional<DateTimeOffset?> dateTimeValue,
        Optional<long> longValue,
        Optional<UnknownArm> unknownValue)
    {
        _dateTimeValue = dateTimeValue;
        _longValue = longValue;
        _unknownValue = unknownValue;
    }

    public static Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi DateTime(DateTimeOffset? value) =>
        new(Optional<DateTimeOffset?>.Some(value), default, default);

    public static Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi Long(long value) =>
        new(default, Optional<long>.Some(value), default);

    internal static Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetDateTime(out DateTimeOffset? value) => _dateTimeValue.TryGetValue(out value);

    public bool TryGetLong(out long value) => _longValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi(DateTimeOffset? value) =>
        DateTime(value);

    public static implicit operator Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi(long value) => Long(value);

    public TResult Match<TResult>(Func<DateTimeOffset?, TResult> onDateTime,
        Func<long, TResult> onLong,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDateTime(out var dateTimeValue) => onDateTime(dateTimeValue),
            _ when TryGetLong(out var longValue) => onLong(longValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi)} holds no value.")
        };

    public void Match(Action<DateTimeOffset?> onDateTime, Action<long> onLong, Action<JsonElement> otherwise)
    {
        if (TryGetDateTime(out var dateTimeValue)) onDateTime(dateTimeValue);
        else if (TryGetLong(out var longValue)) onLong(longValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi)} holds no value.");
    }

    public virtual bool Equals(Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetDateTime(out var value) => other.TryGetDateTime(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLong(out var value) => other.TryGetLong(out var otherValue)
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

        if (TryGetDateTime(out var dateTimeValue))
        {
            hash.Add(0);
            hash.AddValue(dateTimeValue);
        }
        else if (TryGetLong(out var longValue))
        {
            hash.Add(1);
            hash.AddValue(longValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApiConverter : JsonConverter<Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi>
{
    public override Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<DateTimeOffset?>(root, options, out var dateTimeValue))
        {
            return Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi.DateTime(dateTimeValue);
        }
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt64(out var longValue))
            {
                return Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi.Long(longValue);
            }
        }
        return Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetDateTime(out var dateTimeValue))
        {
            JsonSerializer.Serialize(writer, dateTimeValue, options);
        }
        else if (value.TryGetLong(out var longValue))
        {
            JsonSerializer.Serialize(writer, longValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi)} contains no valid value to serialize.");
        }
    }
}
