using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

/// <summary>
/// Liquidation time. By default an integer, Unix milliseconds. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision, and the integer moves to <c>timestamp_ms</c>.
/// </summary>
[JsonConverter(typeof(Timestamp1Converter))]
public record Timestamp1
{
    private readonly Optional<long> _longValue;

    private readonly Optional<DateTimeOffset> _dateTimeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Timestamp1(Optional<long> longValue,
        Optional<DateTimeOffset> dateTimeValue,
        Optional<UnknownArm> unknownValue)
    {
        _longValue = longValue;
        _dateTimeValue = dateTimeValue;
        _unknownValue = unknownValue;
    }

    public static Timestamp1 Long(long value) => new(Optional<long>.Some(value), default, default);

    public static Timestamp1 DateTime(DateTimeOffset value) =>
        new(default, Optional<DateTimeOffset>.Some(value), default);

    internal static Timestamp1 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetLong(out long value) => _longValue.TryGetValue(out value);

    public bool TryGetDateTime(out DateTimeOffset value) => _dateTimeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Timestamp1(long value) => Long(value);

    public static implicit operator Timestamp1(DateTimeOffset value) => DateTime(value);

    public TResult Match<TResult>(Func<long, TResult> onLong,
        Func<DateTimeOffset, TResult> onDateTime,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLong(out var longValue) => onLong(longValue),
            _ when TryGetDateTime(out var dateTimeValue) => onDateTime(dateTimeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Timestamp1)} holds no value.")
        };

    public void Match(Action<long> onLong, Action<DateTimeOffset> onDateTime, Action<JsonElement> otherwise)
    {
        if (TryGetLong(out var longValue)) onLong(longValue);
        else if (TryGetDateTime(out var dateTimeValue)) onDateTime(dateTimeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Timestamp1)} holds no value.");
    }
}

file sealed class Timestamp1Converter : JsonConverter<Timestamp1>
{
    public override Timestamp1 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt64(out var longValue))
            {
                return Timestamp1.Long(longValue);
            }
        }
        if (JsonSerializer.TryDeserialize<DateTimeOffset>(root, options, out var dateTimeValue))
        {
            return Timestamp1.DateTime(dateTimeValue);
        }
        return Timestamp1.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Timestamp1 value, JsonSerializerOptions options)
    {
        if (value.TryGetLong(out var longValue))
        {
            JsonSerializer.Serialize(writer, longValue, options);
        }
        else if (value.TryGetDateTime(out var dateTimeValue))
        {
            JsonSerializer.Serialize(writer, dateTimeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Timestamp1)} contains no valid value to serialize.");
        }
    }
}
