using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(TimestampModelConverter))]
public record TimestampModel
{
    private readonly Optional<long> _longValue;

    private readonly Optional<DateTimeOffset> _dateTimeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TimestampModel(Optional<long> longValue,
        Optional<DateTimeOffset> dateTimeValue,
        Optional<UnknownArm> unknownValue)
    {
        _longValue = longValue;
        _dateTimeValue = dateTimeValue;
        _unknownValue = unknownValue;
    }

    public static TimestampModel Long(long value) => new(Optional<long>.Some(value), default, default);

    public static TimestampModel DateTime(DateTimeOffset value) =>
        new(default, Optional<DateTimeOffset>.Some(value), default);

    internal static TimestampModel Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetLong(out long value) => _longValue.TryGetValue(out value);

    public bool TryGetDateTime(out DateTimeOffset value) => _dateTimeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TimestampModel(long value) => Long(value);

    public static implicit operator TimestampModel(DateTimeOffset value) => DateTime(value);

    public TResult Match<TResult>(Func<long, TResult> onLong,
        Func<DateTimeOffset, TResult> onDateTime,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLong(out var longValue) => onLong(longValue),
            _ when TryGetDateTime(out var dateTimeValue) => onDateTime(dateTimeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TimestampModel)} holds no value.")
        };

    public void Match(Action<long> onLong, Action<DateTimeOffset> onDateTime, Action<JsonElement> otherwise)
    {
        if (TryGetLong(out var longValue)) onLong(longValue);
        else if (TryGetDateTime(out var dateTimeValue)) onDateTime(dateTimeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TimestampModel)} holds no value.");
    }
}

file sealed class TimestampModelConverter : JsonConverter<TimestampModel>
{
    public override TimestampModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt64(out var longValue))
            {
                return TimestampModel.Long(longValue);
            }
        }
        if (JsonSerializer.TryDeserialize<DateTimeOffset>(root, options, out var dateTimeValue))
        {
            return TimestampModel.DateTime(dateTimeValue);
        }
        return TimestampModel.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TimestampModel value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(TimestampModel)} contains no valid value to serialize.");
        }
    }
}
