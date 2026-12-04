using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Value type of the metric. It decides which operators a condition on this metric may use. An <c>enum</c> metric lists its accepted values in <c>values</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeWebhookEventTypeMetric>))]
public sealed class TypeWebhookEventTypeMetric : OpenStringEnum<TypeWebhookEventTypeMetric>
{
    private TypeWebhookEventTypeMetric(string value) : base(value)
    {
    }

    public static readonly TypeWebhookEventTypeMetric Number = new("number");

    public static readonly TypeWebhookEventTypeMetric Integer = new("integer");

    public static readonly TypeWebhookEventTypeMetric String = new("string");

    public static readonly TypeWebhookEventTypeMetric Boolean = new("boolean");

    public static readonly TypeWebhookEventTypeMetric Timestamp = new("timestamp");

    public static readonly TypeWebhookEventTypeMetric Enum = new("enum");

    public TResult Match<TResult>(Func<TResult> onNumber,
        Func<TResult> onInteger,
        Func<TResult> onString,
        Func<TResult> onBoolean,
        Func<TResult> onTimestamp,
        Func<TResult> onEnum,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Number => onNumber(),
            _ when this == Integer => onInteger(),
            _ when this == String => onString(),
            _ when this == Boolean => onBoolean(),
            _ when this == Timestamp => onTimestamp(),
            _ when this == Enum => onEnum(),
            _ => otherwise(Value)
        };

    public void Match(Action onNumber,
        Action onInteger,
        Action onString,
        Action onBoolean,
        Action onTimestamp,
        Action onEnum,
        Action<string> otherwise)
    {
        if (this == Number) onNumber();
        else if (this == Integer) onInteger();
        else if (this == String) onString();
        else if (this == Boolean) onBoolean();
        else if (this == Timestamp) onTimestamp();
        else if (this == Enum) onEnum();
        else otherwise(Value);
    }
}
