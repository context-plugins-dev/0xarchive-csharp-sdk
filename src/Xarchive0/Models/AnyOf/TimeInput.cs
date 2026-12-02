using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

/// <summary>
/// An instant: Unix milliseconds, or an RFC 3339 string such as <c>2026-01-01T00:00:00Z</c> (encode a <c>+</c> offset as <c>%2B</c>). An unparsable value answers 400 <c>invalid_time_range</c>.
/// </summary>
[JsonConverter(typeof(TimeInputConverter))]
public record TimeInput
{
    private readonly Optional<long> _longValue;

    private readonly Optional<DateTimeOffset> _dateTimeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TimeInput(Optional<long> longValue,
        Optional<DateTimeOffset> dateTimeValue,
        Optional<UnknownArm> unknownValue)
    {
        _longValue = longValue;
        _dateTimeValue = dateTimeValue;
        _unknownValue = unknownValue;
    }

    public static TimeInput Long(long value) => new(Optional<long>.Some(value), default, default);

    public static TimeInput DateTime(DateTimeOffset value) =>
        new(default, Optional<DateTimeOffset>.Some(value), default);

    internal static TimeInput Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetLong(out long value) => _longValue.TryGetValue(out value);

    public bool TryGetDateTime(out DateTimeOffset value) => _dateTimeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TimeInput(long value) => Long(value);

    public static implicit operator TimeInput(DateTimeOffset value) => DateTime(value);

    public TResult Match<TResult>(Func<long, TResult> onLong,
        Func<DateTimeOffset, TResult> onDateTime,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLong(out var longValue) => onLong(longValue),
            _ when TryGetDateTime(out var dateTimeValue) => onDateTime(dateTimeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TimeInput)} holds no value.")
        };

    public void Match(Action<long> onLong, Action<DateTimeOffset> onDateTime, Action<JsonElement> otherwise)
    {
        if (TryGetLong(out var longValue)) onLong(longValue);
        else if (TryGetDateTime(out var dateTimeValue)) onDateTime(dateTimeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TimeInput)} holds no value.");
    }
}

file sealed class TimeInputConverter : JsonConverter<TimeInput>
{
    public override TimeInput Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt64(out var longValue))
            {
                return TimeInput.Long(longValue);
            }
        }
        if (JsonSerializer.TryDeserialize<DateTimeOffset>(root, options, out var dateTimeValue))
        {
            return TimeInput.DateTime(dateTimeValue);
        }
        return TimeInput.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TimeInput value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(TimeInput)} contains no valid value to serialize.");
        }
    }
}
