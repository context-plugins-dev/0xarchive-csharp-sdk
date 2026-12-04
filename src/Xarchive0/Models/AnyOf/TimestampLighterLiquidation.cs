using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

/// <summary>
/// Liquidation time. By default an integer, Unix milliseconds. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision, and the integer moves to <c>timestamp_ms</c>.
/// </summary>
[JsonConverter(typeof(TimestampLighterLiquidationConverter))]
public record TimestampLighterLiquidation
{
    private readonly Optional<DateTimeOffset> _dateTimeValue;

    private readonly Optional<long> _longValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TimestampLighterLiquidation(Optional<DateTimeOffset> dateTimeValue,
        Optional<long> longValue,
        Optional<UnknownArm> unknownValue)
    {
        _dateTimeValue = dateTimeValue;
        _longValue = longValue;
        _unknownValue = unknownValue;
    }

    public static TimestampLighterLiquidation DateTime(DateTimeOffset value) =>
        new(Optional<DateTimeOffset>.Some(value), default, default);

    public static TimestampLighterLiquidation Long(long value) => new(default, Optional<long>.Some(value), default);

    internal static TimestampLighterLiquidation Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetDateTime(out DateTimeOffset value) => _dateTimeValue.TryGetValue(out value);

    public bool TryGetLong(out long value) => _longValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TimestampLighterLiquidation(DateTimeOffset value) => DateTime(value);

    public static implicit operator TimestampLighterLiquidation(long value) => Long(value);

    public TResult Match<TResult>(Func<DateTimeOffset, TResult> onDateTime,
        Func<long, TResult> onLong,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDateTime(out var dateTimeValue) => onDateTime(dateTimeValue),
            _ when TryGetLong(out var longValue) => onLong(longValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TimestampLighterLiquidation)} holds no value.")
        };

    public void Match(Action<DateTimeOffset> onDateTime, Action<long> onLong, Action<JsonElement> otherwise)
    {
        if (TryGetDateTime(out var dateTimeValue)) onDateTime(dateTimeValue);
        else if (TryGetLong(out var longValue)) onLong(longValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TimestampLighterLiquidation)} holds no value.");
    }

    public virtual bool Equals(TimestampLighterLiquidation? other)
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

file sealed class TimestampLighterLiquidationConverter : JsonConverter<TimestampLighterLiquidation>
{
    public override TimestampLighterLiquidation Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<DateTimeOffset>(root, options, out var dateTimeValue))
        {
            return TimestampLighterLiquidation.DateTime(dateTimeValue);
        }
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt64(out var longValue))
            {
                return TimestampLighterLiquidation.Long(longValue);
            }
        }
        return TimestampLighterLiquidation.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TimestampLighterLiquidation value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(TimestampLighterLiquidation)} contains no valid value to serialize.");
        }
    }
}
